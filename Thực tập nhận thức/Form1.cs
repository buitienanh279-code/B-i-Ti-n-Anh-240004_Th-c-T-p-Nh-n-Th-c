namespace Thực_tập_nhận_thức
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void maHoa_Click(object sender, EventArgs e)
        {
            FormMaHoa f = new FormMaHoa();
            f.ShowDialog();
        }
    }
}
