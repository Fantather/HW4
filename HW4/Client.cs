using System;
using System.Drawing;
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
    public partial class ClientForm : Form
    {
        private UdpClient udpClient;
        private IPEndPoint serverEndPoint;

        public ClientForm()
        {
            InitializeComponent();
            udpClient = new UdpClient();
            serverEndPoint = new IPEndPoint(IPAddress.Loopback, 8080);
            Task.Run(ReceiveLoop);
        }

        private async void SendButton_Click(object sender, EventArgs e)
        {
            string ingredients = ingredientsTextBox.Text.Trim();
            if (string.IsNullOrEmpty(ingredients)) return;

            RecipeRequest request = new RecipeRequest { Ingredients = ingredients };
            string json = JsonSerializer.Serialize(request);
            byte[] data = Encoding.UTF8.GetBytes(json);

            try
            {
                await udpClient.SendAsync(data, data.Length, serverEndPoint);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка отправки: " + ex.Message);
            }
        }

        private async Task ReceiveLoop()
        {
            while (true)
            {
                try
                {
                    UdpReceiveResult result = await udpClient.ReceiveAsync();
                    string json = Encoding.UTF8.GetString(result.Buffer);
                    RecipeResponse response = JsonSerializer.Deserialize<RecipeResponse>(json);

                    Invoke(new Action(() => ProcessResponse(response)));
                }
                catch (Exception ex)
                {
                    Invoke(new Action(() => resultTextBox.Text = "Ошибка получения ответа: " + ex.Message));
                }
            }
        }

        private void ProcessResponse(RecipeResponse response)
        {
            if (!string.IsNullOrEmpty(response.ErrorMessage))
            {
                resultTextBox.Text = $"ОШИБКА: {response.ErrorMessage}";
                recipePictureBox.Image = null;
                return;
            }

            resultTextBox.Text = $"Название: {response.RecipeName}{Environment.NewLine}{Environment.NewLine}Рецепт:{Environment.NewLine}{response.RecipeText}";

            if (response.ImageData != null && response.ImageData.Length > 0)
            {
                using (MemoryStream ms = new MemoryStream(response.ImageData))
                {
                    recipePictureBox.Image = Image.FromStream(ms);
                }
            }
            else
            {
                recipePictureBox.Image = null;
            }
        }
    }
}