using System;
using System.Windows.Forms;
using MathLibrary;

namespace WinFormsApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            SetupControls();
        }

        private void SetupControls()
        {
            // Настройка формы
            this.Text = "Вычисление выражения";
            this.Size = new System.Drawing.Size(400, 250);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Надпись
            Label label = new Label();
            label.Text = "Вычисление y = ln((x+1)/(x+2)) при x = 3";
            label.Location = new System.Drawing.Point(20, 20);
            label.Size = new System.Drawing.Size(350, 30);
            label.Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Regular);

            // Кнопка вычисления
            Button button = new Button();
            button.Text = "Вычислить";
            button.Location = new System.Drawing.Point(150, 70);
            button.Size = new System.Drawing.Size(100, 30);
            button.Click += button1_Click;

            // TextBox для результата
            textBox1 = new TextBox();
            textBox1.Location = new System.Drawing.Point(100, 120);
            textBox1.Size = new System.Drawing.Size(200, 30);
            textBox1.ReadOnly = true;
            textBox1.TextAlign = HorizontalAlignment.Center;
            textBox1.Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Regular);

            // Добавление элементов на форму
            this.Controls.Add(label);
            this.Controls.Add(button);
            this.Controls.Add(textBox1);
        }

        private TextBox textBox1;

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                double x = 3.0;
                string result = MathCalculator.FormatResult(x, 3);
                textBox1.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}