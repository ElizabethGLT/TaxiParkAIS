using System;
using System.Windows.Forms;
using TaxiParkAIS.UserControls.Dispatcher; // разделы именно диспетчера

namespace TaxiParkAIS.Forms
{
    // Форма диспетчера. Как и AdminForm, наследуется от BaseForm
    public partial class DispatcherForm : BaseForm
    {
        public DispatcherForm()
        {
            InitializeComponent(); // создаёт контролы (в DispatcherForm.Designer.cs)
            ShowSection(0);        // при открытии показываем раздел 0 — создание заказа
        }

        // Показывает раздел с номером i в правой панели pnlContent
        private void ShowSection(int i)
        {
            pnlContent.Controls.Clear(); // очищаем панель от предыдущего UserControl

            UserControl u = null; // сюда положим нужный раздел

            if (i == 0) u = new UcNewOrder();       // раздел 0: оформление нового заказа
            if (i == 1) u = new UcActiveOrders();   // раздел 1: активные заказы
            if (i == 2) u = new UcDispatchControl();// раздел 2: диспетчеризация (назначение водителей/машин)
            if (i == 3) u = new UcSchedule();       // раздел 3: расписание смен

            if (u != null) // если раздел найден
            {
                u.Dock = DockStyle.Fill;    // растягиваем на всю панель
                pnlContent.Controls.Add(u); // добавляем в панель
            }
        }

        // Один обработчик на все кнопки меню
        private void Menu_Click(object sender, EventArgs e)
        {
            var b = sender as Button; // кнопка, по которой кликнули
            if (b == null) return;    // если sender не Button — выходим

            int i = (int)b.Tag; // номер раздела из Tag кнопки

            if (b.Text == "Выйти") { Close(); return; } // кнопка «Выйти» закрывает форму

            ShowSection(i); // иначе показываем выбранный раздел
        }
    }
}