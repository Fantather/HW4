namespace HW4
{
    partial class ClientForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox ingredientsTextBox;
        private System.Windows.Forms.Button sendButton;
        private System.Windows.Forms.TextBox resultTextBox;
        private System.Windows.Forms.PictureBox recipePictureBox;
        private System.Windows.Forms.Label label1;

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
            this.ingredientsTextBox = new System.Windows.Forms.TextBox();
            this.sendButton = new System.Windows.Forms.Button();
            this.resultTextBox = new System.Windows.Forms.TextBox();
            this.recipePictureBox = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.recipePictureBox)).BeginInit();
            this.SuspendLayout();

            this.label1.Location = new System.Drawing.Point(10, 10);
            this.label1.Size = new System.Drawing.Size(200, 20);
            this.label1.Text = "Введите продукты (через запятую):";

            this.ingredientsTextBox.Location = new System.Drawing.Point(10, 30);
            this.ingredientsTextBox.Size = new System.Drawing.Size(350, 20);

            this.sendButton.Location = new System.Drawing.Point(370, 28);
            this.sendButton.Size = new System.Drawing.Size(100, 25);
            this.sendButton.Text = "Найти рецепт";
            this.sendButton.Click += new System.EventHandler(this.SendButton_Click);

            this.resultTextBox.Location = new System.Drawing.Point(10, 70);
            this.resultTextBox.Multiline = true;
            this.resultTextBox.ReadOnly = true;
            this.resultTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.resultTextBox.Size = new System.Drawing.Size(460, 150);

            this.recipePictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.recipePictureBox.Location = new System.Drawing.Point(10, 230);
            this.recipePictureBox.Size = new System.Drawing.Size(200, 200);
            this.recipePictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.ClientSize = new System.Drawing.Size(500, 500);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ingredientsTextBox);
            this.Controls.Add(this.sendButton);
            this.Controls.Add(this.resultTextBox);
            this.Controls.Add(this.recipePictureBox);
            this.Text = "Клиент рецептов";
            ((System.ComponentModel.ISupportInitialize)(this.recipePictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}