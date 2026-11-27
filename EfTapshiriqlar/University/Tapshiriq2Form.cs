using System.Windows.Forms;

namespace EfTapshiriqlar.University
{
    public partial class Tapshiriq2Form : Form
    {
        public Tapshiriq2Form()
        {
            InitializeComponent();
            coursesControl1.DataChanged += (s, e) => gradesControl1.ReloadData();
        }
    }
}
