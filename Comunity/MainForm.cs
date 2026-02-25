namespace Comunity
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btn1_Click_1(object sender, EventArgs e)
        {
            //MessageBox.Show("Тут буде відкриватися нова форма!");
            SetUserInfoForm setUserInfoForm = new SetUserInfoForm();
            //setUserInfoForm.ShowDialog(); 
            if (setUserInfoForm.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("Інформація збережена!");
            }
        }
    }
}
