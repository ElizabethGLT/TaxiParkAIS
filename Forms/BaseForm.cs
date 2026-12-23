using System.Drawing; using System.Windows.Forms;
namespace TaxiParkAIS.Forms 
{ 
    public class BaseForm:Form 
    { 
        public BaseForm()
        { 
            Font=new Font("Segoe UI",9F); 
            BackColor=Color.WhiteSmoke; 
            StartPosition=FormStartPosition.CenterScreen; 
            MinimumSize=new Size(900,600); 
        } 
    } 
}