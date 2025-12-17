using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace CarFinder
{
    public partial class CarFinderRegister : Form
    {
        private string csvFilePath = Path.Combine(Application.StartupPath, "users.csv");
        private bool isPasswordVisible = false;

        public CarFinderRegister()
        {
            InitializeComponent();
            InitializePasswordField();
        }

        private void CarFinderRegister_Load(object sender, EventArgs e)
        {

        }

        // Инициализация поля пароля
        private void InitializePasswordField()
        {
            // Устанавливаем свойство для скрытия пароля (кружочки)
            textBox_Pass.UseSystemPasswordChar = true;
            textBox_Pass.PasswordChar = '●'; // Устанавливаем символ кружочка
            isPasswordVisible = false;
        }

        // Проверка уникальности логина
        private bool IsLoginUnique(string login)
        {
            if (!File.Exists(csvFilePath))
                return true;

            var lines = File.ReadAllLines(csvFilePath);
            for (int i = 1; i < lines.Length; i++) // Пропускаем заголовок
            {
                var columns = lines[i].Split(';');
                if (columns.Length >= 2 && columns[1].ToLower() == login.ToLower())
                {
                   return false; // Логин уже существует
                }
            }
            return true;   
        }

        // Регистрация пользователя
        private bool RegisterUser(string login, string password)
        {
            try
            {
                // Создаем файл с заголовком если его нет
                if (!File.Exists(csvFilePath))
                {
                    File.WriteAllText(csvFilePath, "ID;Login;Password;RegistrationDate\n", Encoding.UTF8);
                }

                // Читаем существующие данные для определения следующего ID
                var lines = File.ReadAllLines(csvFilePath);
                var newId = lines.Length; // ID = количество строк (первая строка - заголовок)

                // Формируем новую строку
                var newLine = $"{newId};{login};{password};{DateTime.Now:yyyy-MM-dd HH:mm:ss}";

                // Добавляем в файл
                using (var writer = new StreamWriter(csvFilePath, true, Encoding.UTF8))
                {
                    writer.WriteLine(newLine);
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка регистрации: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Кнопка "Зарегистрироваться" - button1
        private void button1_Click(object sender, EventArgs e)
        {
            string login = textBox_Log.Text.Trim();
            string password = textBox_Pass.Text;

            // Валидация данных
            if (string.IsNullOrEmpty(login))
            {
                MessageBox.Show("Введите логин!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox_Log.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите пароль!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox_Pass.Focus();
                return;
            }

            if (login.Length < 3)
            {
                MessageBox.Show("Логин должен содержать минимум 3 символа!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox_Log.Focus();
                return;
            }

            if (password.Length < 4)
            {
                MessageBox.Show("Пароль должен содержать минимум 4 символа!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox_Pass.Focus();
                return;
            }

            // Проверяем уникальность логина
            if (!IsLoginUnique(login))
            {
                MessageBox.Show("Этот логин уже занят! Выберите другой.", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox_Log.Focus();
                textBox_Log.SelectAll();
                return;
            }

            // Регистрируем пользователя
            try
            {
                bool success = RegisterUser(login, password);

                if (success)
                {
                    MessageBox.Show("Регистрация прошла успешно!\nТеперь вы можете войти в систему.", "Успех",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Закрываем форму регистрации
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Ошибка при сохранении данных!", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Переключение видимости пароля при клике на pictureBox1
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            TogglePasswordVisibility();
        }

        private void TogglePasswordVisibility()
        {
            if (isPasswordVisible)
            {
                // Скрываем пароль (кружочки)
                textBox_Pass.UseSystemPasswordChar = true;
                textBox_Pass.PasswordChar = '●';
                isPasswordVisible = false;
            }
            else
            {
                // Показываем пароль (обычный текст)
                textBox_Pass.UseSystemPasswordChar = false;
                textBox_Pass.PasswordChar = '\0'; // Убираем символ пароля
                isPasswordVisible = true;
            }

            // Фокусируемся обратно на поле пароля
            textBox_Pass.Focus();
            textBox_Pass.Select(textBox_Pass.Text.Length, 0); // Курсор в конец
        }

        // Обработчики текстовых полей
        private void textBox_Log_TextChanged(object sender, EventArgs e)
        {
            // Можно добавить live-валидацию
            UpdateRegisterButtonState();
        }

        private void textBox_Pass_TextChanged(object sender, EventArgs e)
        {
            // Можно добавить индикатор сложности пароля
            UpdateRegisterButtonState();
        }

        // Обновление состояния кнопки регистрации
        private void UpdateRegisterButtonState()
        {
            bool hasLogin = !string.IsNullOrEmpty(textBox_Log.Text.Trim());
            bool hasPassword = !string.IsNullOrEmpty(textBox_Pass.Text);
            button2.Enabled = hasLogin && hasPassword;
        }

        // Обработка нажатия Enter в текстовых полях
        private void textBox_Log_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                textBox_Pass.Focus();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void textBox_Pass_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && button2.Enabled)
            {
                button1_Click(sender, e);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        // Картинка для справки (pictureBox2)
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Требования для регистрации:\n\n" +
                          "• Логин: минимум 3 символа\n" +
                          "• Пароль: минимум 4 символа\n" +
                          "• Логин должен быть уникальным",
                          "Справка по регистрации",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Обработка нажатия клавиш на форме
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter && button2.Enabled)
            {
                button1_Click_1(null, null);
                return true;
            }
            else if (keyData == Keys.Escape)
            {
                button1_Click_1(null, null);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}