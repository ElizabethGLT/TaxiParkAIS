using System;
using System.Drawing;
using System.Windows.Forms;
using TaxiParkAIS.UserControls.Driver; // разделы водителя
using TaxiParkAIS.Services;            // AppSession — хранит текущего пользователя

namespace TaxiParkAIS.Forms
{
    // Форма водителя. Наследуется от BaseForm
    public partial class DriverForm : BaseForm
    {
        public DriverForm()
        {
            InitializeComponent(); // создаёт контролы (DriverForm.Designer.cs)

            StartPosition = FormStartPosition.CenterScreen; // окно по центру экрана (не Maximized, как у админа/диспетчера)

            ShowSection(0); // при открытии показываем раздел 0 — заказы водителя
        }

        // Показывает раздел с номером i в панели pnlContent
        private void ShowSection(int i)
        {
            try // ловим любые ошибки при создании/добавлении UserControl
            {
                pnlContent.Controls.Clear(); // убираем предыдущий раздел

                UserControl control = null; // сюда положим нужный UserControl

                switch (i) // выбор раздела по номеру
                {
                    case 0:
                        control = new UcDriverOrders(); // раздел 0: мои заказы
                        break;

                    case 1:
                        control = new UcDriverSchedule(); // раздел 1: мои смены
                        break;

                    case 2:
                        control = new UcRepairRequest(); // раздел 2: заявка на ремонт
                        break;
                }

                if (control == null) // неизвестный номер раздела — выходим
                    return;

                control.Dock = DockStyle.Fill; // растягиваем на всю панель

                pnlContent.Controls.Add(control); // добавляем в панель
                control.BringToFront();           // поднимаем на передний план (поверх других)

                pnlContent.Refresh(); // принудительно перерисовываем панель
            }
            catch (Exception ex) // если что-то упало — показываем сообщение, а не роняем приложение
            {
                MessageBox.Show(
                    "Ошибка загрузки раздела:\n\n" + ex.ToString(),
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Один обработчик на все кнопки меню
        private void Menu_Click(object sender, EventArgs e)
        {
            Button button = sender as Button; // кнопка, по которой кликнули

            if (button == null)
                return; // sender не Button — выходим

            if (button.Text == "Выйти") // кнопка «Выйти»
            {
                AppSession.CurrentUser = null; // сбрасываем текущего пользователя (logout)
                Close();                       // закрываем форму
                return;
            }

            if (button.Text == "Связаться с диспетчером") // отдельная кнопка связи
            {
                MessageBox.Show("Обращение к диспетчеру.");
                return;
            }

            ShowSection(Convert.ToInt32(button.Tag)); // иначе — показываем раздел по Tag
        }
    }
}