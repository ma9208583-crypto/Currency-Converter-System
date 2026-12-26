using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    public class BaseForm : Form
    {
        public BaseForm()
        {
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
        }
    }
}
