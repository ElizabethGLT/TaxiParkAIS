
using System.Drawing;
using System.Windows.Forms;
using TaxiParkAIS.Helpers;

namespace TaxiParkAIS.UserControls.Dispatcher
{
    partial class UcDispatchControl
    {
        private Label lblTitle;
        private DataGridView dgvData;

        private Button btnMedicalPassed;
        private Button btnTechnicalPassed;
        private Button btnMedicalFailed;
        private Button btnTechnicalFailed;
        private Button btn0;

        private void InitializeComponent()
        {
            lblTitle = new Label();
            dgvData = new DataGridView();

            btnMedicalPassed = new Button();
            btnTechnicalPassed = new Button();
            btnMedicalFailed = new Button();
            btnTechnicalFailed = new Button();
            btn0 = new Button();

            SuspendLayout();

            BackColor = Color.WhiteSmoke;

            lblTitle = Styler.Title("Выпуск на линию");

            // Таблица смен и результатов осмотров.
            dgvData.Location = new Point(24, 75);
            dgvData.Size = new Size(950, 400);
            Styler.Grid(dgvData);

            // Медосмотр пройден.
            btnMedicalPassed.Text = "Медосмотр пройден";
            btnMedicalPassed.Location = new Point(24, 490);
            btnMedicalPassed.Size = new Size(175, 40);
            Styler.Button(btnMedicalPassed);
            btnMedicalPassed.Click += Inspection_Click;

            // Техосмотр пройден.
            btnTechnicalPassed.Text = "Техосмотр пройден";
            btnTechnicalPassed.Location = new Point(214, 490);
            btnTechnicalPassed.Size = new Size(175, 40);
            Styler.Button(btnTechnicalPassed);
            btnTechnicalPassed.Click += Inspection_Click;

            // Медосмотр не пройден.
            btnMedicalFailed.Text = "Медосмотр не пройден";
            btnMedicalFailed.Location = new Point(404, 490);
            btnMedicalFailed.Size = new Size(175, 40);
            Styler.Button(btnMedicalFailed);
            btnMedicalFailed.Click += Inspection_Click;

            // Техосмотр не пройден.
            btnTechnicalFailed.Text = "Техосмотр не пройден";
            btnTechnicalFailed.Location = new Point(594, 490);
            btnTechnicalFailed.Size = new Size(175, 40);
            Styler.Button(btnTechnicalFailed);
            btnTechnicalFailed.Click += Inspection_Click;

            // Выпуск на линию.
            btn0.Text = "Допустить к смене";
            btn0.Location = new Point(784, 490);
            btn0.Size = new Size(190, 40);
            Styler.Button(btn0);
            btn0.Click += Action_Click;

            Controls.Add(lblTitle);
            Controls.Add(dgvData);

            Controls.Add(btnMedicalPassed);
            Controls.Add(btnTechnicalPassed);
            Controls.Add(btnMedicalFailed);
            Controls.Add(btnTechnicalFailed);
            Controls.Add(btn0);

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
