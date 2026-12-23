
using System;
using System.Windows.Forms;
using TaxiParkAIS.Services;

namespace TaxiParkAIS.UserControls.Admin
{
    public partial class UcRepairRequests : UserControl
    {
        private readonly DatabaseService db = new DatabaseService();

        public UcRepairRequests()
        {
            InitializeComponent();
            LoadData();
        }

        // Загрузка всех заявок
        private void LoadData()
        {
            dgvData.Columns.Clear();
            dgvData.AutoGenerateColumns = true;

            dgvData.DataSource = db.QueryProcedure(
                "dbo.GetRepairRequests");
        }

        private void Action_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvData.CurrentRow == null)
                {
                    MessageBox.Show("Выберите заявку.");
                    return;
                }

                int id = Convert.ToInt32(
                    dgvData.CurrentRow.Cells["ID"].Value);

                // Одобрение заявки: автомобиль переводится в ремонт
                if (sender == btn0)
                {
                    db.ExecuteProcedure(
                        "dbo.ApproveRepairRequest",
                        DatabaseService.P("@RepairId", id));

                    MessageBox.Show(
                        "Заявка одобрена. Смена завершена, " +
                        "автомобиль переведён в ремонт.");
                }
                // Отклонение заявки
                else if (sender == btn1)
                {
                    db.ExecuteProcedure(
                        "dbo.RejectRepairRequest",
                        DatabaseService.P("@RepairId", id));

                    MessageBox.Show("Заявка отклонена.");
                }
                // Назначение ТО
                else if (sender == btn2)
                {
                    db.ExecuteProcedure(
                        "dbo.AssignRepairToMaintenance",
                        DatabaseService.P("@RepairId", id));

                    MessageBox.Show(
                        "ТО назначено. Смена завершена, " +
                        "автомобиль переведён на техническое обслуживание.");
                }
                else
                {
                    return;
                }

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось обработать заявку: " + ex.Message);
            }
        }
    }
}
