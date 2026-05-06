using System;
using System.Windows.Forms;

namespace GreetingApp
{
    public partial class Form1 : Form
    {
        private TextBox nameTextBox;
        private Button greetButton;
        private ListBox resultListBox;

        public Form1()
        {
            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            Label titleLabel = new Label();
            titleLabel.Text = "Приветствие по имени";
            titleLabel.Font = new System.Drawing.Font("Arial", 14, System.Drawing.FontStyle.Bold);
            titleLabel.Location = new System.Drawing.Point(120, 20);
            titleLabel.Size = new System.Drawing.Size(200, 30);

            Label nameLabel = new Label();
            nameLabel.Text = "Введите имя:";
            nameLabel.Location = new System.Drawing.Point(50, 70);
            nameLabel.Size = new System.Drawing.Size(80, 20);

            nameTextBox = new TextBox();
            nameTextBox.Location = new System.Drawing.Point(140, 70);
            nameTextBox.Size = new System.Drawing.Size(150, 20);

            greetButton = new Button();
            greetButton.Text = "Поздороваться";
            greetButton.Location = new System.Drawing.Point(140, 100);
            greetButton.Size = new System.Drawing.Size(120, 30);
            greetButton.Click += GreetUser;

            Label resultLabel = new Label();
            resultLabel.Text = "Результат:";
            resultLabel.Location = new System.Drawing.Point(50, 150);
            resultLabel.Size = new System.Drawing.Size(100, 20);

            resultListBox = new ListBox();
            resultListBox.Location = new System.Drawing.Point(50, 170);
            resultListBox.Size = new System.Drawing.Size(300, 100);

            this.Controls.Add(titleLabel);
            this.Controls.Add(nameLabel);
            this.Controls.Add(nameTextBox);
            this.Controls.Add(greetButton);
            this.Controls.Add(resultLabel);
            this.Controls.Add(resultListBox);
        }

        private void SayHelloTo(string name)
        {
            if (!string.IsNullOrWhiteSpace(name))
            {
                resultListBox.Items.Add("Hello, " + name + "!");
            }
            else
            {
                MessageBox.Show("Введите имя");
            }
        }

        private void GreetUser(object sender, EventArgs e)
        {
            SayHelloTo(nameTextBox.Text);
            nameTextBox.Clear();
        }
    }
}