
using System.Drawing;
using System.Windows.Forms;
using TaxiParkAIS.Helpers;

namespace TaxiParkAIS.UserControls.Admin
{
    partial class UcManageCars
    {
        private Label lblTitle;
        private DataGridView dgvData;

        private Button btn0; // Добавить машину
        private Button btn1; // Списать
        private Button btn2; // Продлить ОСАГО
        private Button btn3; // Отправить на ТО
        private Button btn4; // Вернуть в резерв

        private void InitializeComponent()
        {
            lblTitle = new Label();
            dgvData = new DataGridView();

            btn0 = new Button();
            btn1 = new Button();
            btn2 = new Button();
            btn3 = new Button();
            btn4 = new Button();

            SuspendLayout();

            BackColor = Color.WhiteSmoke;

            lblTitle = Styler.Title("Учет автопарка");

            dgvData.Location = new Point(24, 75);
            dgvData.Size = new Size(950, 430);
            Styler.Grid(dgvData);

            dgvData.Columns.Add("Марка", "Марка");
            dgvData.Columns.Add("Модель", "Модель");
            dgvData.Columns.Add("Год", "Год");
            dgvData.Columns.Add("VIN", "VIN");
            dgvData.Columns.Add("Госномер", "Госномер");
            dgvData.Columns.Add("Пробег", "Пробег");
            dgvData.Columns.Add("Статус", "Статус");
            dgvData.Columns.Add("Срок ОСАГО", "Срок ОСАГО");
            dgvData.Columns.Add("Срок ТО", "Срок ТО");

            btn0.Text = "Добавить машину";
            btn0.Location = new Point(24, 525);
            btn0.Size = new Size(170, 40);
            Styler.Button(btn0);
            btn0.Click += Action_Click;

            btn1.Text = "Списать";
            btn1.Location = new Point(214, 525);
            btn1.Size = new Size(170, 40);
            Styler.Button(btn1);
            btn1.Click += Action_Click;

            btn2.Text = "Продлить ОСАГО";
            btn2.Location = new Point(404, 525);
            btn2.Size = new Size(170, 40);
            Styler.Button(btn2);
            btn2.Click += Action_Click;

            btn3.Text = "Отправить на ТО";
            btn3.Location = new Point(594, 525);
            btn3.Size = new Size(170, 40);
            Styler.Button(btn3);
            btn3.Click += Action_Click;

            btn4.Text = "Вернуть в резерв";
            btn4.Location = new Point(784, 525);
            btn4.Size = new Size(170, 40);
            Styler.Button(btn4);
            btn4.Click += Action_Click;

            Controls.Add(lblTitle);
            Controls.Add(dgvData);

            Controls.Add(btn0);
            Controls.Add(btn1);
            Controls.Add(btn2);
            Controls.Add(btn3);
            Controls.Add(btn4);

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
