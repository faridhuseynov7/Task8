using System.Windows.Forms;
using EfTapshiriqlar.Library;
using EfTapshiriqlar.University;

namespace EfTapshiriqlar
{
    public partial class MainMenuForm : Form
    {
        public MainMenuForm()
        {
            InitializeComponent();

            btnTapshiriq1.Click += (s, e) => { using (var f = new Tapshiriq1Form()) f.ShowDialog(); };
            btnTapshiriq2.Click += (s, e) => { using (var f = new Tapshiriq2Form()) f.ShowDialog(); };
            btnTapshiriq3.Click += (s, e) => { using (var f = new Tapshiriq3Form()) f.ShowDialog(); };
        }
    }
}
