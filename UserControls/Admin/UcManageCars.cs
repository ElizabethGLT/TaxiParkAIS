
using System;
using System.Windows.Forms;
using TaxiParkAIS.Services;
using TaxiParkAIS.Helpers;

namespace TaxiParkAIS.UserControls.Admin
{
    public partial class UcManageCars : UserControl
    {
        private readonly DatabaseService db = new DatabaseService();

        public UcManageCars()
        {
            InitializeComponent();
            LoadData();
        }

        // Загрузка автомобилей
        private void LoadData()
        {
            dgvData.Columns.Clear();
            dgvData.AutoGenerateColumns = true;

            dgvData.DataSource = db.QueryProcedure(
                "dbo.GetManageCars");
        }

        // ID выбранного автомобиля
        private int Id()
        {
            return dgvData.CurrentRow == null
                ? 0
                : Convert.ToInt32(
                    dgvData.CurrentRow.Cells["ID"].Value);
        }

        private void Action_Click(object sender, EventArgs e)
        {
            try
            {
                Button b = sender as Button;

                if (b == btn0)
                {
                    AddCar();
                    LoadData();
                    return;
                }

                int id = Id();

                if (id == 0)
                {
                    MessageBox.Show("Выберите автомобиль.");
                    return;
                }

                if (b == btn1)
                    ScrapCar(id);

                else if (b == btn2)
                    ExtendInsurance(id);

                else if (b == btn3)
                    SendToMaintenance(id);

                else if (b == btn4)
                    ReturnToReserve(id);

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка операции с автомобилем: " + ex.Message);
            }
        }

        // Добавление автомобиля
        private void AddCar()
        {
            string make = UiDialogs.Ask(
                "Добавление автомобиля", "Марка:");

            if (String.IsNullOrWhiteSpace(make))
                return;

            string model = UiDialogs.Ask(
                "Добавление автомобиля", "Модель:");

            if (String.IsNullOrWhiteSpace(model))
                return;

            int year = UiDialogs.AskInt(
                "Добавление автомобиля",
                "Год выпуска:",
                DateTime.Now.Year);

            if (year < 1980 || year > DateTime.Now.Year + 1)
            {
                MessageBox.Show("Указан некорректный год выпуска.");
                return;
            }

            string plate = UiDialogs.Ask(
                "Добавление автомобиля",
                "Государственный номер:");

            if (String.IsNullOrWhiteSpace(plate))
                return;

            string vin = UiDialogs.Ask(
                "Добавление автомобиля",
                "VIN (можно оставить пустым):");

            string maintenanceText = UiDialogs.Ask(
                "Добавление автомобиля",
                "Дата следующего ТО (ГГГГ-ММ-ДД, можно оставить пустой):");

            object maintenanceDate = DBNull.Value;

            if (!String.IsNullOrWhiteSpace(maintenanceText))
            {
                DateTime parsedDate;

                if (!DateTime.TryParse(
                    maintenanceText, out parsedDate))
                {
                    MessageBox.Show(
                        "Некорректная дата следующего ТО.");
                    return;
                }

                maintenanceDate = parsedDate.Date;
            }

            db.ExecuteProcedure(
                "dbo.AddCar",
                DatabaseService.P("@Make", make.Trim()),
                DatabaseService.P("@Model", model.Trim()),
                DatabaseService.P("@ManufactureYear", year),
                DatabaseService.P("@Plate", plate.Trim()),
                DatabaseService.P(
                    "@VIN",
                    String.IsNullOrWhiteSpace(vin)
                        ? null
                        : vin.Trim()),
                DatabaseService.P(
                    "@MaintenanceUntil", maintenanceDate));

            MessageBox.Show("Автомобиль добавлен.");
        }

        // Списание автомобиля
        private void ScrapCar(int id)
        {
            if (!UiDialogs.Confirm(
                "Списать выбранный автомобиль?"))
                return;

            db.ExecuteProcedure(
                "dbo.ScrapCar",
                DatabaseService.P("@CarId", id));

            MessageBox.Show("Автомобиль списан.");
        }

        // Продление ОСАГО
        private void ExtendInsurance(int id)
        {
            string d = UiDialogs.Ask(
                "ОСАГО",
                "Новая дата окончания ОСАГО (ГГГГ-ММ-ДД):");

            if (String.IsNullOrWhiteSpace(d))
                return;

            DateTime date;

            if (!DateTime.TryParse(d, out date))
            {
                MessageBox.Show("Некорректная дата ОСАГО.");
                return;
            }

            db.ExecuteProcedure(
                "dbo.ExtendCarInsurance",
                DatabaseService.P("@CarId", id),
                DatabaseService.P("@InsuranceUntil", date.Date));

            MessageBox.Show("Срок ОСАГО обновлён.");
        }

        // Отправка автомобиля на ТО
        private void SendToMaintenance(int id)
        {
            if (!UiDialogs.Confirm(
                "Отправить выбранный автомобиль на техническое обслуживание?"))
                return;

            db.ExecuteProcedure(
                "dbo.SendCarToMaintenance",
                DatabaseService.P("@CarId", id));

            MessageBox.Show("Автомобиль отправлен на ТО.");
        }

        // Возврат автомобиля после ремонта или ТО
        private void ReturnToReserve(int id)
        {
            string d = UiDialogs.Ask(
                "Возврат автомобиля в резерв",
                "Укажите дату следующего ТО (ГГГГ-ММ-ДД):");

            if (String.IsNullOrWhiteSpace(d))
                return;

            DateTime nextMaintenance;

            if (!DateTime.TryParse(d, out nextMaintenance))
            {
                MessageBox.Show(
                    "Некорректная дата следующего ТО.");
                return;
            }

            if (nextMaintenance.Date < DateTime.Today)
            {
                MessageBox.Show(
                    "Дата следующего ТО не может быть в прошлом.");
                return;
            }

            if (!UiDialogs.Confirm(
                "Подтвердить завершение обслуживания и вернуть автомобиль в резерв?"))
                return;

            db.ExecuteProcedure(
                "dbo.ReturnCarToReserve",
                DatabaseService.P("@CarId", id),
                DatabaseService.P(
                    "@MaintenanceUntil", nextMaintenance.Date));

            MessageBox.Show(
                "Автомобиль возвращён в резерв. " +
                "Дата следующего ТО обновлена.");
        }
    }
}
