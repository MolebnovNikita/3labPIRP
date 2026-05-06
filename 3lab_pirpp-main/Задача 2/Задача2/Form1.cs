using System;
using System.Windows.Forms;

namespace AgeCalculatorApp
{
    public partial class Form1 : Form
    {
        private TextBox birthYearTextBox;
        private Button calculateButton;
        private ListBox resultListBox;

        public Form1()
        {
            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            Label titleLabel = new Label();
            titleLabel.Text = "Калькулятор возраста";
            titleLabel.Font = new System.Drawing.Font("Arial", 14, System.Drawing.FontStyle.Bold);
            titleLabel.Location = new System.Drawing.Point(130, 20);
            titleLabel.Size = new System.Drawing.Size(200, 30);

            Label birthYearLabel = new Label();
            birthYearLabel.Text = "Год рождения:";
            birthYearLabel.Location = new System.Drawing.Point(50, 70);
            birthYearLabel.Size = new System.Drawing.Size(90, 20);

            birthYearTextBox = new TextBox();
            birthYearTextBox.Location = new System.Drawing.Point(150, 70);
            birthYearTextBox.Size = new System.Drawing.Size(100, 20);

            calculateButton = new Button();
            calculateButton.Text = "Рассчитать возраст";
            calculateButton.Location = new System.Drawing.Point(150, 110);
            calculateButton.Size = new System.Drawing.Size(140, 30);
            calculateButton.Click += CalculateAge;

            Label resultLabel = new Label();
            resultLabel.Text = "Результаты:";
            resultLabel.Location = new System.Drawing.Point(50, 160);
            resultLabel.Size = new System.Drawing.Size(100, 20);

            resultListBox = new ListBox();
            resultListBox.Location = new System.Drawing.Point(50, 180);
            resultListBox.Size = new System.Drawing.Size(300, 100);

            this.Controls.Add(titleLabel);
            this.Controls.Add(birthYearLabel);
            this.Controls.Add(birthYearTextBox);
            this.Controls.Add(calculateButton);
            this.Controls.Add(resultLabel);
            this.Controls.Add(resultListBox);
        }

        private void CalculateAge(int birthYear, int currentYear)
        {
            int age = currentYear - birthYear;
            resultListBox.Items.Add("Возраст: " + age + " лет (родился в " + birthYear + ")");
        }

        private void CalculateAge(object sender, EventArgs e)
        {
            if (int.TryParse(birthYearTextBox.Text, out int birthYear))
            {
                int currentYear = 2026;

                if (birthYear <= currentYear)
                {
                    CalculateAge(birthYear, currentYear);
                }
                else
                {
                    MessageBox.Show("Год рождения не может быть больше текущего года");
                }
            }
            else
            {
                MessageBox.Show("Введите корректный год рождения");
            }
        }
    }
}