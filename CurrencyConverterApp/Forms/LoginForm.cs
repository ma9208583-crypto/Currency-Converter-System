using System;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    public partial class LoginForm : BaseForm
    {
        public LoginForm()
        {
            InitializeComponent();

            // ربط الحقلين بدالة منع صوت الجرس
            txtUsername.KeyPress += StopEnterBeep;
            txtPassword.KeyPress += StopEnterBeep;
        }

        // منع صوت الجرس عند الضغط على Enter
        private void StopEnterBeep(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
            }
        }

        // إظهار وإخفاء كلمة المرور
        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPassword.Checked)
            {
                txtPassword.PasswordChar = '\0';
                txtPassword.UseSystemPasswordChar = false;
                chkShowPassword.Text = "إخفاء كلمة المرور";
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;
                chkShowPassword.Text = "إظهار كلمة المرور";
            }
        }

        // تنفيذ تسجيل الدخول
        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblMessage.Visible = false;

            // التحقق من اسم المستخدم
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                lblMessage.Text = "يرجى إدخال اسم المستخدم";
                lblMessage.ForeColor = Color.Red;
                lblMessage.Visible = true;

                txtUsername.Focus();
                return;
            }

            // التحقق من كلمة المرور
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblMessage.Text = "يرجى إدخال كلمة المرور";
                lblMessage.ForeColor = Color.Red;
                lblMessage.Visible = true;

                txtPassword.Focus();
                return;
            }

            // التحقق من بيانات الدخول
            if (txtUsername.Text.Trim() == "Admin" &&
                txtPassword.Text == "123")
            {
                MainForm mainForm = new MainForm();

                this.Hide();
                mainForm.ShowDialog();

                // تنظيف الحقول بعد العودة
                txtUsername.Clear();
                txtPassword.Clear();
                lblMessage.Visible = false;

                this.Show();
                txtUsername.Focus();
            }
            else
            {
                lblMessage.Text = "اسم المستخدم أو كلمة المرور غير صحيحة";
                lblMessage.ForeColor = Color.Red;
                lblMessage.Visible = true;

                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        // الانتقال من اسم المستخدم إلى كلمة المرور
        private void txtUsername_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;

                if (string.IsNullOrWhiteSpace(txtUsername.Text))
                {
                    lblMessage.Text = "يرجى إدخال اسم المستخدم";
                    lblMessage.ForeColor = Color.Red;
                    lblMessage.Visible = true;

                    txtUsername.Focus();
                    return;
                }

                lblMessage.Visible = false;
                txtPassword.Focus();
            }
        }

        // تنفيذ تسجيل الدخول عند الضغط على Enter في كلمة المرور
        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;

                btnLogin.PerformClick();
            }
        }
    }
}