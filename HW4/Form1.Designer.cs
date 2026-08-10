namespace HW4
{
    partial class ServerForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox logTextBox;
        private System.Windows.Forms.Button toggleServerButton;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.logTextBox = new System.Windows.Forms.TextBox();
            this.toggleServerButton = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.logTextBox.Location = new System.Drawing.Point(10, 50);
            this.logTextBox.Multiline = true;
            this.logTextBox.ReadOnly = true;
            this.logTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.logTextBox.Size = new System.Drawing.Size(460, 300);

            this.toggleServerButton.Location = new System.Drawing.Point(10, 10);
            this.toggleServerButton.Size = new System.Drawing.Size(150, 30);
            this.toggleServerButton.Text = "Запустить сервер";
            this.toggleServerButton.Click += new System.EventHandler(this.ToggleServerButton_Click);

            this.ClientSize = new System.Drawing.Size(500, 400);
            this.Controls.Add(this.logTextBox);
            this.Controls.Add(this.toggleServerButton);
            this.Text = "Сервер рецептов";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}