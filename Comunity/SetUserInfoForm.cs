using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Comunity
{
    public partial class SetUserInfoForm : Form
    {
        public SetUserInfoForm()
        {
            InitializeComponent();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            errorPro1.Clear();
            bool isValid = true;
            string errorMessage = "Будь ласка, виправте наступні помилки:\n";

            if (string.IsNullOrWhiteSpace(TxtPib.Text))
            {
                errorPro1.SetError(TxtPib, "Будь ласка, введіть ПІБ");
                errorMessage += "- Не вказано ПІБ\n";
                isValid = false;
            }

            if (TxtPhone.Text.Length < 10)
            {
                errorPro1.SetError(TxtPhone, "Номер телефону занадто короткий");
                errorMessage += "- Некоректний номер телефону\n";
                isValid = false;
            }

            if (!int.TryParse(TxtAge.Text, out int age) || age < 0 || age > 120)
            {
                errorPro1.SetError(TxtAge, "Введіть коректний вік (0-120)");
                errorMessage += "- Некоректно вказано вік\n";
                isValid = false;
            }

            if (isValid)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(errorMessage, "Помилка заповнення", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}

