
using System.Drawing;
using System.Windows.Forms;
using TaxiParkAIS.Helpers;

namespace TaxiParkAIS.Forms
{
    partial class AdminForm
    {
        private Panel pnlMenu, pnlContent;
        private Label lblBrand;

        private Button btn0;
        private Button btn1;
        private Button btn2;
        private Button btn3;
        private Button btn4;

        private void InitializeComponent()
        {
            pnlMenu = new Panel();
            pnlContent = new Panel();
            lblBrand = new Label();

            btn0 = new Button();
            btn1 = new Button();
            btn2 = new Button();
            btn3 = new Button();
            btn4 = new Button();

            SuspendLayout();

            Text = "Таксопарк — Администратор";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1050, 650);

            // Левая панель меню.
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Width = 200;
            pnlMenu.BackColor = Styler.Blue;

            // Логотип.
            lblBrand.Text = "TAXI PARK";
            lblBrand.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblBrand.ForeColor = Styler.Yellow;
            lblBrand.Location = new Point(18, 22);
            lblBrand.Size = new Size(170, 45);

            pnlMenu.Controls.Add(lblBrand);

            // Управление сотрудниками.
            btn0.Text = "Управление сотрудниками";
            btn0.Location = new Point(0, 88);
            btn0.Tag = 0;
            Styler.Menu(btn0);
            btn0.Click += Menu_Click;
            pnlMenu.Controls.Add(btn0);

            // Учет автопарка.
            btn1.Text = "Учет автопарка";
            btn1.Location = new Point(0, 143);
            btn1.Tag = 1;
            Styler.Menu(btn1);
            btn1.Click += Menu_Click;
            pnlMenu.Controls.Add(btn1);

            // Тарифы и аналитика.
            btn2.Text = "Тарифы и аналитика";
            btn2.Location = new Point(0, 198);
            btn2.Tag = 2;
            Styler.Menu(btn2);
            btn2.Click += Menu_Click;
            pnlMenu.Controls.Add(btn2);

            // Заявки на ремонт.
            btn3.Text = "Заявки на ремонт";
            btn3.Location = new Point(0, 253);
            btn3.Tag = 3;
            Styler.Menu(btn3);
            btn3.Click += Menu_Click;
            pnlMenu.Controls.Add(btn3);

            // Выход.
            btn4.Text = "Выйти";
            btn4.Location = new Point(0, 308);
            btn4.Tag = 4;
            Styler.Menu(btn4);
            btn4.Click += Menu_Click;
            pnlMenu.Controls.Add(btn4);

            // Правая панель содержимого.
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.BackColor = Color.WhiteSmoke;
            pnlContent.Padding = new Padding(18);

            Controls.Add(pnlContent);
            Controls.Add(pnlMenu);

            ResumeLayout(false);
        }
    }
}
