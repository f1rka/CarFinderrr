using System;
using System.IO;
using System.Windows.Forms;

namespace CarFinder
{
    public partial class Form1 : Form
    {
        private string csvFilePath = Path.Combine(Application.StartupPath, "users.csv");
        private bool isPasswordVisible = false;

        public Form1()
        {
            InitializeComponent();
            textBox_Pass.UseSystemPasswordChar = true;
            textBox_Pass.PasswordChar = '●';

            // Инициализация прогресс-бара
            progressBar1.Visible = false;
            progressBar1.Style = ProgressBarStyle.Continuous;
            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;
            progressBar1.Value = 0;
        }

        // Кнопка "Войти"
        private void button1_Click(object sender, EventArgs e)
        {
            string login = textBox_Log.Text.Trim();
            string password = textBox_Pass.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Показываем прогресс-бар и блокируем кнопки
            progressBar1.Visible = true;
            progressBar1.Value = 0;
            button1.Enabled = false;
            button2.Enabled = false;

            // Запускаем таймер на 2.5 секунды с обновлением прогресса
            Timer progressTimer = new Timer();
            progressTimer.Interval = 10; // Обновляем каждые 25мс
            int progress = 0;
            progressTimer.Tick += (s, args) =>
            {
                progress += 1;
                progressBar1.Value = progress;

                if (progress >= 100)
                {
                    progressTimer.Stop();
                    progressTimer.Dispose();

                    // Проверяем логин и пароль после загрузки
                    bool isValid = ValidateCredentials(login, password);

                    // Скрываем прогресс-бар
                    progressBar1.Visible = false;
                    button1.Enabled = true;
                    button2.Enabled = true;

                    if (isValid)
                    {
                        MessageBox.Show("Вход выполнен успешно!", "Успех",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        OpenMainApplication();
                    }
                    else
                    {
                        MessageBox.Show("Неверный логин или пароль!", "Ошибка",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                        textBox_Pass.Focus();
                        textBox_Pass.SelectAll();
                    }
                }
            };
            progressTimer.Start();
        }

        // Проверка логина и пароля
        private bool ValidateCredentials(string login, string password)
        {
            try
            {
                if (!File.Exists(csvFilePath)) return false;

                var lines = File.ReadAllLines(csvFilePath);
                for (int i = 1; i < lines.Length; i++)
                {
                    var columns = lines[i].Split(';');
                    if (columns.Length >= 3)
                    {
                        if (columns[1].ToLower() == login.ToLower() && columns[2] == password)
                            return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка проверки данных: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Открытие главного приложения
        private void OpenMainApplication()
        {
            MainApplicationForm mainForm = new MainApplicationForm();
            mainForm.FormClosed += (s, args) => this.Close();
            mainForm.Show();
            this.Hide();
        }

        // Кнопка "Регистрация"
        private void button2_Click(object sender, EventArgs e)
        {
            CarFinderRegister carFinderRegister = new CarFinderRegister();
            carFinderRegister.FormClosed += (s, args) => this.Show();
            carFinderRegister.Show();
            this.Hide();
        }

        // Переключение видимости пароля
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            isPasswordVisible = !isPasswordVisible;
            textBox_Pass.UseSystemPasswordChar = !isPasswordVisible;
            textBox_Pass.PasswordChar = isPasswordVisible ? '\0' : '●';
        }

        // Обработка нажатия Enter
        private void textBox_Log_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                textBox_Pass.Focus();
        }

        private void textBox_Pass_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrEmpty(textBox_Log.Text.Trim()) && !string.IsNullOrEmpty(textBox_Pass.Text))
                button1_Click(sender, e);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}