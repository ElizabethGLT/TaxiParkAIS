using System.Drawing;
using System.Windows.Forms;
using TaxiParkAIS.Helpers;

namespace TaxiParkAIS.UserControls.Driver
{
    partial class UcRepairRequest
    {
        // Поля-контролы
        private Label lblTitle, lblCar, lblDescription; // заголовок + 2 подписи
        private ComboBox cmbCar;                         // выбор машины
        private TextBox txtDescription;                  // описание неисправности
        private Button btnSend;                          // «Отправить заявку»

        private void InitializeComponent()
        {
            // 1. Создание экземпляров
            lblTitle = new Label();
            lblCar = new Label();
            lblDescription = new Label();
            cmbCar = new ComboBox();
            txtDescription = new TextBox();
            btnSend = new Button();

            SuspendLayout();

            // 2. Фон
            BackColor = Color.WhiteSmoke;

            // 3. Заголовок
            lblTitle = Styler.Title("Заявка на ремонт");

            // 4. Подпись + ComboBox машины
            lblCar.Text = "Выберите машину";
            lblCar.Location = new Point(24, 100);
            lblCar.AutoSize = true;

            cmbCar.Location = new Point(24, 125);
            cmbCar.Size = new Size(380, 32);
            Styler.Combo(cmbCar);
            cmbCar.Items.AddRange(new object[] {
                "Toyota Camry — А123АА",
                "Kia Rio — В456ВВ",
                "Hyundai Solaris — С789СС"
            });
            cmbCar.SelectedIndex = 0;

            // 5. Подпись + многострочное поле описания
            lblDescription.Text = "Описание проблемы";
            lblDescription.Location = new Point(24, 185);
            lblDescription.AutoSize = true;

            txtDescription.Location = new Point(24, 210);
            txtDescription.Size = new Size(600, 150);   // большое поле
            txtDescription.Multiline = true;            // многострочное
            txtDescription.ScrollBars = ScrollBars.Vertical; // вертикальная прокрутка
            Styler.Text(txtDescription);

            // 6. Кнопка
            btnSend.Text = "Отправить заявку";
            btnSend.Location = new Point(24, 390);
            btnSend.Size = new Size(200, 42);
            Styler.Button(btnSend);
            btnSend.Click += Send_Click;

            // 7. Добавляем всё на UserControl
            Controls.AddRange(new Control[]
            {
                lblTitle, lblCar, cmbCar, lblDescription, txtDescription, btnSend
            });

            ResumeLayout(false);
        }
    }
}