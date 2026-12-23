using System.Drawing;
using System.Windows.Forms;
using TaxiParkAIS.Helpers;

namespace TaxiParkAIS.UserControls.Admin
{
    partial class UcAccessControl
    {
        private Label lblTitle;
        private DataGridView dgvData;

        private Button btn0;
        private Button btn1;
        private Button btn2;
        private Button btn3;

        private void InitializeComponent()
        {
            lblTitle = new Label();
            dgvData = new DataGridView();

            btn0 = new Button();
            btn1 = new Button();
            btn2 = new Button();
            btn3 = new Button();

            SuspendLayout();

            BackColor = Color.WhiteSmoke;

            lblTitle = Styler.Title("Контроль допуска");

            dgvData.Location = new Point(24, 75);
            dgvData.Size = new Size(950, 410);

            Styler.Grid(dgvData);

            btn0.Text = "Медосмотр пройден";
            btn0.Location = new Point(24, 505);
            btn0.Size = new Size(210, 40);
            Styler.Button(btn0);
            btn0.Click += Action_Click;

            btn1.Text = "Техосмотр пройден";
            btn1.Location = new Point(244, 505);
            btn1.Size = new Size(210, 40);
            Styler.Button(btn1);
            btn1.Click += Action_Click;

            btn2.Text = "Медосмотр не пройден";
            btn2.Location = new Point(464, 505);
            btn2.Size = new Size(210, 40);
            Styler.Button(btn2);
            btn2.Click += Action_Click;

            btn3.Text = "Техосмотр не пройден";
            btn3.Location = new Point(684, 505);
            btn3.Size = new Size(210, 40);
            Styler.Button(btn3);
            btn3.Click += Action_Click;

            Controls.Add(lblTitle);
            Controls.Add(dgvData);
            Controls.Add(btn0);
            Controls.Add(btn1);
            Controls.Add(btn2);
            Controls.Add(btn3);

            ResumeLayout(false);
            PerformLayout();
        }
    }
}