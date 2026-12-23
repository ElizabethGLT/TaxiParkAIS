
using System;
using System.Windows.Forms;
using TaxiParkAIS.Services;

namespace TaxiParkAIS.UserControls.Dispatcher
{
    public partial class UcDispatchControl : UserControl
    {
        private readonly DatabaseService db = new DatabaseService();

        public UcDispatchControl()
        {
            InitializeComponent();
            EnsureTodayChecks();
            LoadData();
        }

        // Создаёт записи осмотров на сегодня для водителей,
        // которым назначена смена на текущую дату.
        private void EnsureTodayChecks()
        {
            db.ExecuteProcedure("dbo.EnsureTodayChecks");
        }

        // Загружает смены и результаты осмотров на сегодня.
        // Загружает смены и результаты осмотров на сегодня.
        private void LoadData()
        {
            dgvData.Columns.Clear();
            dgvData.AutoGenerateColumns = true;

            dgvData.DataSource = db.QueryProcedure(
                "dbo.GetTodayDispatchChecks"
            );

            if (dgvData.Columns.Contains("ID"))
                dgvData.Columns["ID"].Visible = false;
        }

        // Обработчик четырёх кнопок отметки осмотров.

        private void Inspection_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvData.CurrentRow == null)
                {
                    MessageBox.Show("Выберите водителя.");
                    return;
                }

                int id = Convert.ToInt32(
                    dgvData.CurrentRow.Cells["ID"].Value);

                string inspectionType;
                bool passed;

                if (sender == btnMedicalPassed)
                {
                    inspectionType = "Medical";
                    passed = true;
                }
                else if (sender == btnTechnicalPassed)
                {
                    inspectionType = "Technical";
                    passed = true;
                }
                else if (sender == btnMedicalFailed)
                {
                    inspectionType = "Medical";
                    passed = false;
                }
                else if (sender == btnTechnicalFailed)
                {
                    inspectionType = "Technical";
                    passed = false;
                }
                else
                {
                    return;
                }

                db.ExecuteProcedure(
                    "dbo.UpdateVehicleCheck",
                    DatabaseService.P("@CheckId", id),
                    DatabaseService.P("@InspectionType", inspectionType),
                    DatabaseService.P("@Passed", passed)
                );

                LoadData();

                MessageBox.Show("Результат осмотра успешно изменён.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка изменения результата осмотра: " + ex.Message);

                LoadData();
            }
        }


        // Выпуск водителя на линию.
        private void Action_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvData.CurrentRow == null)
                {
                    MessageBox.Show("Выберите водителя.");
                    return;
                }

                int checkId = Convert.ToInt32(
                    dgvData.CurrentRow.Cells["ID"].Value);

                db.ExecuteProcedure(
                    "dbo.ReleaseShift",
                    DatabaseService.P("@CheckId", checkId)
                );

                LoadData();

                MessageBox.Show("Водитель успешно выпущен на линию.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка выпуска на линию: " + ex.Message);

                LoadData();
            }
        }
    }
}
