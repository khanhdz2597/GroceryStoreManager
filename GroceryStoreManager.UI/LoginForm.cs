using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GroceryStoreManager.DAL.Data;
using Microsoft.EntityFrameworkCore;

namespace GroceryStoreManager.UI
{
    public partial class LoginForm : Form
    {
        private readonly AppDbContext _db;

        public LoginForm(AppDbContext db)
        {
            InitializeComponent();
            _db = db;
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            var username = txtUsername.Text.Trim();
            var password = txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu",
                    "Thiếu dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var user = await _db.UserAccounts
                .AsNoTracking()
                .FirstOrDefaultAsync(u =>
                    u.Username == username &&
                    u.PasswordHash == password &&
                    u.IsActive);

            if (user == null)
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu",
                    "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Đăng nhập thành công!",
                "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Hide();
            var mainForm = new Form1(_db);
            mainForm.FormClosed += (s, args) => this.Close();
            mainForm.Show();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
