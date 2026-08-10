using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using RecipeApp.Shared;

namespace HW4
{
    public partial class ServerForm : Form
    {
        private UdpClient udpServer;
        private bool isRunning;
        private readonly int port = 8080;
        private readonly int maxClients = 5;
        private readonly int maxRequestsPerHour = 10;
        private readonly TimeSpan inactivityTimeout = TimeSpan.FromMinutes(10);

        private ConcurrentDictionary<IPEndPoint, ClientSession> activeClients;
        private System.Windows.Forms.Timer cleanupTimer;

        private class ClientSession
        {
            public DateTime LastActivity { get; set; }
            public List<DateTime> RequestTimestamps { get; set; }
            public DateTime ConnectionTime { get; set; }

            public ClientSession()
            {
                RequestTimestamps = new List<DateTime>();
                ConnectionTime = DateTime.Now;
                LastActivity = DateTime.Now;
            }
        }

        public ServerForm()
        {
            InitializeComponent();
            activeClients = new ConcurrentDictionary<IPEndPoint, ClientSession>();
            cleanupTimer = new System.Windows.Forms.Timer();
            cleanupTimer.Interval = 60000;
            cleanupTimer.Tick += CleanupTimer_Tick;
        }

        private void ToggleServerButton_Click(object sender, EventArgs e)
        {
            if (isRunning)
            {
                StopServer();
            }
            else
            {
                StartServer();
            }
        }

        private void StartServer()
        {
            try
            {
                udpServer = new UdpClient(port);
                isRunning = true;
                toggleServerButton.Text = "Остановить сервер";
                Log("Сервер запущен на порту " + port);
                cleanupTimer.Start();
                Task.Run(ReceiveLoop);
            }
            catch (Exception ex)
            {
                Log("Ошибка запуска: " + ex.Message);
            }
        }

        private void StopServer()
        {
            isRunning = false;
            cleanupTimer.Stop();
            udpServer?.Close();
            activeClients.Clear();
            toggleServerButton.Text = "Запустить сервер";
            Log("Сервер остановлен.");
        }

        private async Task ReceiveLoop()
        {
            while (isRunning)
            {
                try
                {
                    UdpReceiveResult result = await udpServer.ReceiveAsync();
                    ProcessRequest(result);
                }
                catch (ObjectDisposedException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    Invoke(new Action(() => Log("Ошибка приема данных: " + ex.Message)));
                }
            }
        }

        private void ProcessRequest(UdpReceiveResult result)
        {
            IPEndPoint clientEndPoint = result.RemoteEndPoint;
            DateTime now = DateTime.Now;

            if (!activeClients.ContainsKey(clientEndPoint))
            {
                if (activeClients.Count >= maxClients)
                {
                    SendError(clientEndPoint, "Сервер перегружен. Превышено количество одновременных подключений.");
                    Invoke(new Action(() => Log($"Отказ в подключении {clientEndPoint}. Достигнут лимит клиентов.")));
                    return;
                }

                activeClients.TryAdd(clientEndPoint, new ClientSession());
                Invoke(new Action(() => Log($"Новое подключение: {clientEndPoint}. Время: {now}")));
            }

            ClientSession session = activeClients[clientEndPoint];
            session.LastActivity = now;

            DateTime hourAgo = now.AddHours(-1);
            session.RequestTimestamps.RemoveAll(t => t < hourAgo);

            if (session.RequestTimestamps.Count >= maxRequestsPerHour)
            {
                SendError(clientEndPoint, "Превышен лимит запросов (10 в час). Попробуйте позже.");
                Invoke(new Action(() => Log($"Клиент {clientEndPoint} превысил лимит запросов.")));
                return;
            }

            session.RequestTimestamps.Add(now);

            try
            {
                string json = Encoding.UTF8.GetString(result.Buffer);
                RecipeRequest request = JsonSerializer.Deserialize<RecipeRequest>(json);

                Invoke(new Action(() => Log($"Запрос от {clientEndPoint}: {request.Ingredients}")));

                RecipeResponse response = GenerateRecipe(request.Ingredients);
                SendResponse(clientEndPoint, response);
            }
            catch
            {
                SendError(clientEndPoint, "Неверный формат запроса.");
            }
        }

        private RecipeResponse GenerateRecipe(string ingredients)
        {
            string lowerIngredients = ingredients.ToLower();
            RecipeResponse response = new RecipeResponse();

            if (lowerIngredients.Contains("курица") && lowerIngredients.Contains("салат"))
            {
                response.RecipeName = "Салат Цезарь";
                response.RecipeText = "Нарежьте курицу, Добавьте листья салата, Заправьте соусом и добавьте сухарики";
                response.ImageData = File.ReadAllBytes(@"Images\Цезарь.jpeg");
            }
            else if (lowerIngredients.Contains("яйцо"))
            {
                response.RecipeName = "Яичница";
                response.RecipeText = "Разбейте яйца на сковороду и жарьте до готовности";
                response.ImageData = File.ReadAllBytes(@"Images\Яичница.jpeg");
            }
            else
            {
                response.RecipeName = "Импровизация";
                response.RecipeText = $"Смешайте {ingredients} и запекайте 20 минут";
                response.ImageData = GenerateDummyImage(Color.Gray, "Блюдо");
            }

            return response;
        }

        private byte[] GenerateDummyImage(Color bgColor, string text)
        {
            using (Bitmap bmp = new Bitmap(100, 100))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(bgColor);
                    using (Font font = new Font("Arial", 8))
                    using (SolidBrush brush = new SolidBrush(Color.Black))
                    {
                        g.DrawString(text, font, brush, new PointF(10, 40));
                    }
                }
                using (MemoryStream ms = new MemoryStream())
                {
                    bmp.Save(ms, ImageFormat.Jpeg);
                    return ms.ToArray();
                }
            }
        }

        private void SendResponse(IPEndPoint endPoint, RecipeResponse response)
        {
            string json = JsonSerializer.Serialize(response);
            byte[] data = Encoding.UTF8.GetBytes(json);
            udpServer.SendAsync(data, data.Length, endPoint);
        }

        private void SendError(IPEndPoint endPoint, string errorMessage)
        {
            RecipeResponse response = new RecipeResponse { ErrorMessage = errorMessage };
            SendResponse(endPoint, response);
        }

        private void CleanupTimer_Tick(object sender, EventArgs e)
        {
            DateTime threshold = DateTime.Now - inactivityTimeout;
            List<IPEndPoint> toRemove = new List<IPEndPoint>();

            foreach (var kvp in activeClients)
            {
                if (kvp.Value.LastActivity < threshold)
                {
                    toRemove.Add(kvp.Key);
                }
            }

            foreach (var ip in toRemove)
            {
                activeClients.TryRemove(ip, out _);
                Log($"Клиент {ip} отключен по тайм-ауту (неактивен более 10 минут).");
            }
        }

        private void Log(string message)
        {
            if (logTextBox.InvokeRequired)
            {
                logTextBox.Invoke(new Action(() => Log(message)));
                return;
            }
            logTextBox.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
        }
    }
}