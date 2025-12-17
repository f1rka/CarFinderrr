using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace CarFinder
{
    public partial class MainApplicationForm : Form
    {
        public MainApplicationForm()
        {
            InitializeComponent();
        }

        private void MainApplicationForm_Load(object sender, EventArgs e)
        {
            string carsFilePath = Path.Combine(Application.StartupPath, "cars.csv");

            var lines = File.ReadAllLines(carsFilePath, Encoding.GetEncoding(1251));

            for (int i = 1; i < lines.Length; i++)
            {
                var columns = lines[i].Split(';');

                var panel = new Panel();
                panel.Size = new Size(250, 350);
                panel.BorderStyle = BorderStyle.FixedSingle;
                panel.Margin = new Padding(10);

                var pbImage = new PictureBox();
                pbImage.Size = new Size(230, 130);
                pbImage.Location = new Point(10, 10);
                pbImage.SizeMode = PictureBoxSizeMode.Zoom;
                string imagePath = Path.Combine(Application.StartupPath, columns[23]);
                if (File.Exists(imagePath))
                    pbImage.Image = Image.FromFile(imagePath);
                else
                    pbImage.BackColor = Color.LightGray;
                panel.Controls.Add(pbImage);

                var lblName = new Label();
                lblName.Location = new Point(10, 150);
                lblName.Size = new Size(230, 20);
                lblName.Text = columns[0];
                lblName.Font = new Font("Arial", 10, FontStyle.Bold);
                panel.Controls.Add(lblName);

                var lblYear = new Label();
                lblYear.Location = new Point(10, 175);
                lblYear.Size = new Size(230, 15);
                lblYear.Text = $"Год: {columns[1]}";
                panel.Controls.Add(lblYear);

                var lblPrice = new Label();
                lblPrice.Location = new Point(10, 195);
                lblPrice.Size = new Size(230, 15);
                lblPrice.Text = $"Цена: {columns[2]} руб.";
                lblPrice.ForeColor = Color.Green;
                lblPrice.Font = new Font("Arial", 9, FontStyle.Bold);
                panel.Controls.Add(lblPrice);

                var lblMileage = new Label();
                lblMileage.Location = new Point(10, 215);
                lblMileage.Size = new Size(230, 15);
                lblMileage.Text = $"Пробег: {columns[3]} км";
                panel.Controls.Add(lblMileage);

                var lblEngine = new Label();
                lblEngine.Location = new Point(10, 235);
                lblEngine.Size = new Size(230, 15);
                lblEngine.Text = $"Двигатель: {columns[4]}L {columns[5]} л.с.";
                panel.Controls.Add(lblEngine);

                var lblTransmission = new Label();
                lblTransmission.Location = new Point(10, 255);
                lblTransmission.Size = new Size(230, 15);
                lblTransmission.Text = $"КПП: {columns[6]}";
                panel.Controls.Add(lblTransmission);

                var lblFuel = new Label();
                lblFuel.Location = new Point(10, 275);
                lblFuel.Size = new Size(230, 15);
                lblFuel.Text = $"Топливо: {columns[8]}";
                panel.Controls.Add(lblFuel);

                var lblDrive = new Label();
                lblDrive.Location = new Point(10, 295);
                lblDrive.Size = new Size(230, 15);
                lblDrive.Text = $"Привод: {columns[9]}";
                panel.Controls.Add(lblDrive);

                var btnDetails = new Button();
                btnDetails.Location = new Point(10, 315);
                btnDetails.Size = new Size(230, 25);
                btnDetails.Text = "Подробнее";
                btnDetails.Tag = columns;
                btnDetails.Click += (s, args) =>
                {
                    var btn = (Button)s;
                    var carData = (string[])btn.Tag;

                    var detailsForm = new Form();
                    detailsForm.Size = new Size(500, 600);
                    detailsForm.Text = carData[0];

                    var tabControl = new TabControl();
                    tabControl.Dock = DockStyle.Fill;
                    detailsForm.Controls.Add(tabControl);

                    var tabInfo = new TabPage("Информация");
                    tabControl.Controls.Add(tabInfo);

                    var tabOrder = new TabPage("Оставить заявку");
                    tabControl.Controls.Add(tabOrder);

                    var infoPanel = new Panel();
                    infoPanel.Dock = DockStyle.Fill;
                    infoPanel.AutoScroll = true;
                    tabInfo.Controls.Add(infoPanel);

                    int yPos = 10;
                    string[] labels = {
                        "Название", "Год", "Цена", "Пробег", "Объем двигателя", "Мощность",
                        "Коробка", "Тип двигателя", "Топливо", "Привод", "Расход", "Страна марки",
                        "Класс автомобиля", "Количество дверей", "Количество мест", "Расположение руля",
                        "Объем багажника", "Объем топливного бака", "Тип передней подвески",
                        "Тип задней подвески", "Передние тормоза", "Задние тормоза", "Серийный номер"
                    };

                    for (int j = 0; j < carData.Length - 1 && j < labels.Length; j++)
                    {
                        var lbl = new Label();
                        lbl.Location = new Point(10, yPos);
                        lbl.Size = new Size(450, 20);
                        lbl.Text = $"{labels[j]}: {carData[j]}";
                        infoPanel.Controls.Add(lbl);
                        yPos += 25;
                    }

                    var orderPanel = new Panel();
                    orderPanel.Dock = DockStyle.Fill;
                    tabOrder.Controls.Add(orderPanel);

                    var lblFIO = new Label();
                    lblFIO.Location = new Point(10, 20);
                    lblFIO.Size = new Size(150, 20);
                    lblFIO.Text = "ФИО:";
                    orderPanel.Controls.Add(lblFIO);

                    var txtFIO = new TextBox();
                    txtFIO.Location = new Point(160, 20);
                    txtFIO.Size = new Size(300, 20);
                    orderPanel.Controls.Add(txtFIO);

                    var lblEmail = new Label();
                    lblEmail.Location = new Point(10, 50);
                    lblEmail.Size = new Size(150, 20);
                    lblEmail.Text = "Email:";
                    orderPanel.Controls.Add(lblEmail);

                    var txtEmail = new TextBox();
                    txtEmail.Location = new Point(160, 50);
                    txtEmail.Size = new Size(300, 20);
                    orderPanel.Controls.Add(txtEmail);

                    var lblPhone = new Label();
                    lblPhone.Location = new Point(10, 80);
                    lblPhone.Size = new Size(150, 20);
                    lblPhone.Text = "Телефон:";
                    orderPanel.Controls.Add(lblPhone);

                    var txtPhone = new TextBox();
                    txtPhone.Location = new Point(160, 80);
                    txtPhone.Size = new Size(300, 20);
                    orderPanel.Controls.Add(txtPhone);

                    var btnSubmit = new Button();
                    btnSubmit.Location = new Point(160, 120);
                    btnSubmit.Size = new Size(150, 30);
                    btnSubmit.Text = "Оставить заявку";
                    btnSubmit.Click += (ss, ee) =>
                    {
                        var orderLine = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss};{carData[0]};{carData[22]};{txtFIO.Text};{txtEmail.Text};{txtPhone.Text}";
                        File.AppendAllText("Заказы.csv", orderLine + Environment.NewLine, Encoding.UTF8);
                        MessageBox.Show("Заявка отправлена!");
                        detailsForm.Close();
                    };
                    orderPanel.Controls.Add(btnSubmit);

                    detailsForm.ShowDialog();
                };
                panel.Controls.Add(btnDetails);

                flowLayoutPanel1.Controls.Add(panel);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            foreach (Panel panel in flowLayoutPanel1.Controls)
            {
                var lblName = panel.Controls.OfType<Label>().FirstOrDefault();
                if (lblName != null)
                {
                    panel.Visible = lblName.Text.ToLower().Contains(textBox1.Text.ToLower());
                }
            }
        }
    }
}