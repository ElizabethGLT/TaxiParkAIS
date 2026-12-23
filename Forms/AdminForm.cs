
using System;
using System.Windows.Forms;
using TaxiParkAIS.UserControls.Admin;

namespace TaxiParkAIS.Forms
{
    public partial class AdminForm : BaseForm
    {
        public AdminForm()
        {
            InitializeComponent();
            ShowSection(0);
        }

        private void ShowSection(int i)
        {
            pnlContent.Controls.Clear();

            UserControl u = null;

            if (i == 0) u = new UcManageEmployees();
            if (i == 1) u = new UcManageCars();
            if (i == 2) u = new UcAnalytics();
            if (i == 3) u = new UcRepairRequests();

            if (u != null)
            {
                u.Dock = DockStyle.Fill;
                pnlContent.Controls.Add(u);
            }
        }

        private void Menu_Click(object sender, EventArgs e)
        {
            var b = sender as Button;
            if (b == null) return;

            int i = (int)b.Tag;

            if (i == 4)
            {
                Close();
                return;
            }

            ShowSection(i);
        }
    }
}
