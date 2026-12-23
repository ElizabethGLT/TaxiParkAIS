
using System;
using System.Windows.Forms;
using TaxiParkAIS.Services;

namespace TaxiParkAIS.UserControls.Admin
{
    public partial class UcAccessControl : UserControl
    {
        private readonly DatabaseService db = new DatabaseService();

        public UcAccessControl()
        {
            InitializeComponent();

            EnsureTodayChecks();
            LoadData();
        }

        // Создание записей осмотров на сегодня
        private void EnsureTodayChecks()
        {
            try
            {
                db.ExecuteProcedure("dbo.EnsureTodayChecks");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка создания записей осмотров: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Загрузка таблицы допусков
        private void LoadData()
        {
            try
            {
                dgvData.Columns.Clear();
                dgvData.AutoGenerateColumns = true;

                dgvData.DataSource = db.QueryProcedure(
                    "dbo.GetTodayVehicleChecks"
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки допусков: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Обработка кнопок «пройден / не пройден»
        private void Action_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvData.CurrentRow == null)
                {
                    MessageBox.Show("Выберите водителя.");
                    return;
                }

                int id = Convert.ToInt32(
                    dgvData.CurrentRow.Cells["ID"].Value
                );

                string inspectionType;
                bool passed;

                if (sender == btn0)
                {
                    inspectionType = "Medical";
                    passed = true;
                }
                else if (sender == btn1)
                {
                    inspectionType = "Technical";
                    passed = true;
                }
                else if (sender == btn2)
                {
                    inspectionType = "Medical";
                    passed = false;
                }
                else
                {
                    inspectionType = "Technical";
                    passed = false;
                }

                // Обновление результата через хранимую процедуру
                db.ExecuteProcedure(
                    "dbo.UpdateVehicleCheck",
                    DatabaseService.P("@CheckId", id),
                    DatabaseService.P("@InspectionType", inspectionType),
                    DatabaseService.P("@Passed", passed)
                );

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка изменения допуска: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
