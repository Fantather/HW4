namespace HW4
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            ServerForm serverForm = new ServerForm();
            serverForm.Show();

            Application.Run(new ClientForm());
        }
    }
}