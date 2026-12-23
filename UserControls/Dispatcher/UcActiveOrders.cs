using System;
using System.Data;
using System.Windows.Forms;
using TaxiParkAIS.Services;

namespace TaxiParkAIS.UserControls.Dispatcher
{
    public partial class UcActiveOrders : UserControl
    {
        private readonly DatabaseService db = new DatabaseService();

        public UcActiveOrders()
        {
            InitializeComponent();
            LoadData();
        }

        // Загрузка всех заказов с клиентом и водителем
        private void LoadData()
        {
            dgvData.Columns.Clear();
            dgvData.AutoGenerateColumns = true;

            dgvData.DataSource = db.QueryProcedure(
                "dbo.GetAllOrders"
            );
        }

        // Id выбранного заказа (0 — если ничего не выбрано)
        private int Id()
        {
            return dgvData.CurrentRow == null
                ? 0
                : Convert.ToInt32(dgvData.CurrentRow.Cells["Заказ"].Value);
        }

        // Свободные водители, допущенные к работе сегодня (для замены)
        private DataTable GetAvailableDrivers(int orderId)
        {
            return db.QueryProcedure(
                "dbo.GetAvailableDriversForOrder",
                DatabaseService.P("@OrderId", orderId)
            );
        }

        // Диалог выбора нового водителя + сохранение
        private void ChangeDriver(int orderId)
        {
            DataTable drivers = GetAvailableDrivers(orderId);

            if (drivers.Rows.Count == 0)
            {
                MessageBox.Show("Сейчас нет свободных водителей, допущенных к работе.");
                return;
            }

            // Диалог собирается в коде (не в дизайнере)
            Form dialog = new Form
            {
                Text = "Выбор нового водителя",
                Width = 400,
                Height = 160,
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            ComboBox cmbDriver = new ComboBox
            {
                Left = 15,
                Top = 15,
                Width = 350,
                DropDownStyle = ComboBoxStyle.DropDownList,
                DataSource = drivers,              // источник — DataTable
                DisplayMember = "FullName",        // что видит пользователь
                ValueMember = "EmployeeId"         // что хранится как значение
            };

            Button btnSave = new Button
            {
                Text = "Назначить",
                Left = 185,
                Top = 65,
                Width = 85,
                DialogResult = DialogResult.OK
            };
            Button btnCancel = new Button
            {
                Text = "Отмена",
                Left = 280,
                Top = 65,
                Width = 85,
                DialogResult = DialogResult.Cancel
            };

            dialog.Controls.Add(cmbDriver);
            dialog.Controls.Add(btnSave);
            dialog.Controls.Add(btnCancel);
            dialog.AcceptButton = btnSave;
            dialog.CancelButton = btnCancel;

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return; // отмена

            // Выбранная строка — DataRowView (обёртка над DataRow)
            DataRowView selected = cmbDriver.SelectedItem as DataRowView;
            if (selected == null) return;

            int driver = Convert.ToInt32(selected["EmployeeId"]);
            int car = Convert.ToInt32(selected["CarId"]);

            // Повторная проверка доступности ПРИ СОХРАНЕНИИ (защита от гонки)
            try
            {
                db.ExecuteProcedure(
                    "dbo.ChangeOrderDriver",
                    DatabaseService.P("@OrderId", orderId),
                    DatabaseService.P("@DriverId", driver),
                    DatabaseService.P("@CarId", car)
                );

                MessageBox.Show("Водитель успешно заменён.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось назначить водителя:\n" + ex.Message);
            }
        }

        private void Action_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Id();
                if (id == 0) { MessageBox.Show("Выберите заказ."); return; }

                if (sender == btn0) // Отменить заказ
                {
                    db.ExecuteProcedure(
                        "dbo.CancelOrder",
                        DatabaseService.P("@OrderId", id)
                    );

                    MessageBox.Show("Заказ отменён.");
                }
                else if (sender == btn1) // Заменить водителя
                {
                    ChangeDriver(id);
                }
                else // Позвонить водителю — показать телефон
                {
                    DataTable phoneTable = db.QueryProcedure(
                        "dbo.GetOrderDriverPhone",
                        DatabaseService.P("@OrderId", id)
                    );

                    object phone = phoneTable.Rows.Count > 0
                        ? phoneTable.Rows[0]["Phone"]
                        : DBNull.Value;

                    MessageBox.Show(
                        phone == DBNull.Value || phone == null
                            ? "Водитель не назначен."
                            : "Телефон водителя: " + phone);
                }

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка обработки заказа: " + ex.Message);
            }
        }
    }
}