using System;
using System.Windows.Forms;
using TaxiParkAIS.Forms;

namespace TaxiParkAIS
{
    // internal — класс доступен только внутри сборки TaxiParkAIS
    // static — нельзя создать экземпляр, только статические члены
    internal static class Program
    {
        // [STAThread] — атрибут: главный поток должен быть STA (Single-Threaded Apartment)
        [STAThread]
        static void Main()
        {
            // 1. Включить визуальные стили Windows (современный вид контролов)
            Application.EnableVisualStyles();

            // 2. Использовать GDI+ для отрисовки текста (совместимость с .NET 1.x)
            Application.SetCompatibleTextRenderingDefault(false);

            // 3. Запустить цикл сообщений Windows с главной формой LoginForm
            Application.Run(new LoginForm());
        }
    }
}