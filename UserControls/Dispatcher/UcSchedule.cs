
using System;
using System.Data;
using System.Windows.Forms;
using TaxiParkAIS.Services;
using TaxiParkAIS.Helpers;
using System.Drawing;

namespace TaxiParkAIS.UserControls.Dispatcher
{
    public partial class UcSchedule : UserControl
    {
        private readonly DatabaseService db = new DatabaseService();

        public UcSchedule()
        {
            InitializeComponent();
            LoadData();
        }

        // Загрузка всех смен
        private void LoadData()
        {
            dgvData.Columns.Clear();
            dgvData.AutoGenerateColumns = true;

            dgvData.DataSource = db.Query(@"
                SELECT s.ShiftId AS [ID],
                       e.FullName AS [Водитель],
                       c.Plate AS [Автомобиль],
                       s.ShiftDate AS [Дата],
                       s.ShiftType AS [Смена],
                       s.Status AS [Статус]
                FROM dbo.Shifts s
                JOIN dbo.Employees e ON e.EmployeeId = s.DriverId
                JOIN dbo.Cars c ON c.CarId = s.CarId
                ORDER BY s.ShiftDate DESC");
        }

        private int SelectedId()
        {
            if (dgvData.CurrentRow == null) return 0;
            return Convert.ToInt32(dgvData.CurrentRow.Cells["ID"].Value);
        }

        private void Action_Click(object sender, EventArgs e)
        {
            try
            {
                if (sender == btn0) AddShift();
                if (sender == btn1) DeleteShift();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка работы со сменами: " + ex.Message);
            }
        }

        // Добавление смены
        private void AddShift()
        {
            Form form = new Form
            {
                Text = "Назначение смены",
                Width = 520,
                Height = 330,
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Label lblDate = new Label
            {
                Text = "Дата смены:",
                Location = new Point(20, 20),
                Size = new Size(150, 25)
            };

            DateTimePicker datePicker = new DateTimePicker
            {
                Location = new Point(180, 20),
                Size = new Size(280, 25),
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy",
                Value = DateTime.Today
            };

            Label lblDriver = new Label
            {
                Text = "Водитель:",
                Location = new Point(20, 65),
                Size = new Size(150, 25)
            };

            ComboBox cmbDriver = new ComboBox
            {
                Location = new Point(180, 65),
                Size = new Size(280, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            Label lblCar = new Label
            {
                Text = "Автомобиль:",
                Location = new Point(20, 110),
                Size = new Size(150, 25)
            };

            ComboBox cmbCar = new ComboBox
            {
                Location = new Point(180, 110),
                Size = new Size(280, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            Label lblType = new Label
            {
                Text = "Тип смены:",
                Location = new Point(20, 155),
                Size = new Size(150, 25)
            };

            ComboBox cmbType = new ComboBox
            {
                Location = new Point(180, 155),
                Size = new Size(280, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbType.Items.AddRange(new object[] { "Дневная", "Ночная" });
            cmbType.SelectedIndex = 0;

            Button btnSave = new Button
            {
                Text = "Назначить смену",
                Location = new Point(180, 210),
                Size = new Size(170, 35),
                DialogResult = DialogResult.None
            };

            Button btnCancel = new Button
            {
                Text = "Отмена",
                Location = new Point(360, 210),
                Size = new Size(100, 35),
                DialogResult = DialogResult.Cancel
            };

            form.Controls.AddRange(new Control[]
            {
                lblDate, datePicker,
                lblDriver, cmbDriver,
                lblCar, cmbCar,
                lblType, cmbType,
                btnSave, btnCancel
            });

            LoadAvailableOptions(datePicker.Value, cmbDriver, cmbCar);

            datePicker.ValueChanged += (s, e) =>
            {
                LoadAvailableOptions(datePicker.Value, cmbDriver, cmbCar);
            };

            btnSave.Click += (s, e) =>
            {
                if (cmbDriver.SelectedValue == null)
                {
                    MessageBox.Show("Нет доступных водителей на выбранную дату.");
                    return;
                }

                if (cmbCar.SelectedValue == null)
                {
                    MessageBox.Show(
                        "Нет свободных автомобилей с действующим ОСАГО и не наступившим сроком ТО.");
                    return;
                }

                int driver = Convert.ToInt32(cmbDriver.SelectedValue);
                int car = Convert.ToInt32(cmbCar.SelectedValue);
                DateTime date = datePicker.Value.Date;
                string type = cmbType.Text;

                try
                {
                    db.ExecuteProcedure(
                        "dbo.CreateShift",
                        DatabaseService.P("@DriverId", driver),
                        DatabaseService.P("@CarId", car),
                        DatabaseService.P("@ShiftDate", date),
                        DatabaseService.P("@ShiftType", type)
                    );

                    MessageBox.Show("Смена успешно назначена.");

                    form.DialogResult = DialogResult.OK;
                    form.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Ошибка при назначении смены:\n" + ex.Message);
                }
            };

            form.CancelButton = btnCancel;

            if (form.ShowDialog(this) == DialogResult.OK)
                LoadData();
        }

        // Загрузка доступных водителей и автомобилей
        // Загрузка доступных водителей и автомобилей
        private void LoadAvailableOptions(
            DateTime date,
            ComboBox cmbDriver,
            ComboBox cmbCar)
        {
            // Получаем доступных водителей
            DataTable drivers = db.QueryProcedure(
                "dbo.GetAvailableShiftOptions",
                DatabaseService.P("@ShiftDate", date.Date),
                DatabaseService.P("@OptionType", "Drivers")
            );

            cmbDriver.DataSource = null;
            cmbDriver.Items.Clear();
            cmbDriver.DataSource = drivers;
            cmbDriver.DisplayMember = "FullName";
            cmbDriver.ValueMember = "EmployeeId";

            // Получаем доступные автомобили
            DataTable cars = db.QueryProcedure(
                "dbo.GetAvailableShiftOptions",
                DatabaseService.P("@ShiftDate", date.Date),
                DatabaseService.P("@OptionType", "Cars")
            );

            cmbCar.DataSource = null;
            cmbCar.Items.Clear();
            cmbCar.DataSource = cars;
            cmbCar.DisplayMember = "CarDisplay";
            cmbCar.ValueMember = "CarId";
        }

        // Удаление запланированной смены
        // Удаление запланированной смены
        private void DeleteShift()
        {
            int id = SelectedId();

            if (id == 0)
            {
                MessageBox.Show("Выберите смену.");
                return;
            }

            if (!UiDialogs.Confirm(
                "Удалить выбранную запланированную смену?"))
            {
                return;
            }

            try
            {
                db.ExecuteProcedure(
                    "dbo.DeleteScheduledShift",
                    DatabaseService.P("@ShiftId", id)
                );

                MessageBox.Show("Смена успешно удалена.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось удалить смену:\n" + ex.Message);
            }

            LoadData();
        }
    }
}
