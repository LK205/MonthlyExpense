using MonthlyExpense.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MonthlyExpense
{
    public partial class frmLogin : Form
    {
        public int _type = 0;
        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            if (_type == 2)
            {
                txtPassword.Properties.UseSystemPasswordChar = false;
            }
            //getLastlog();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (_type == 1)
            {
                string passwords = MD5.EncryptPassword(txtPassword.Text);

                string query = $"UPDATE dbo.Config SET Password =  '{passwords}'";
                SQLHelper.ExecuteQuery(query);
                this.DialogResult = DialogResult.OK;
            }
            else if (_type == 2)
            {
                long totalCash = TextUtils.ToLong(txtPassword.Text);
                if(totalCash == 0)
                {
                    MessageBox.Show("Invalid cash amount. Please enter a valid number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string query = $"UPDATE dbo.Config SET TotalCash = TotalCash  +  {totalCash}";
                SQLHelper.ExecuteQuery(query);
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                string passwords = MD5.EncryptPassword(txtPassword.Text);
                ConfigModel config = SQLHelper.FindAll<ConfigModel>().FirstOrDefault();
                if (config != null && config.Password == passwords)
                {
                    this.Hide();
                    frmMain frm = new frmMain();
                    frm.ShowDialog();
                    //saveLaslog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Incorrect password. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void saveLaslog()
        {
            bool isOK = true;
            string strPath = Application.StartupPath.ToString() + @"\LastLog.ini";
            File.Delete(strPath);
            FileStream file = new FileStream(strPath, FileMode.OpenOrCreate, FileAccess.Write);
            StreamWriter w = new StreamWriter(file);
            w.Write(txtPassword.Text);
            w.Write("\r\n");
            w.Close();
            file.Close();
        }

        private void getLastlog()
        {
            string pLastLog = "";
            string strPath = Application.StartupPath.ToString() + @"\LastLog.ini";
            FileStream file = new FileStream(strPath, FileMode.OpenOrCreate, FileAccess.Read);
            StreamReader sr = new StreamReader(file);
            int i = 0;
            while (i < 4)
            {
                if (i == 0)
                    pLastLog = sr.ReadLine();

                i++;
            }
            sr.Close();
            file.Close();
            txtPassword.Text = pLastLog;
        }
        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin_Click(null, null);
            }
        }
    }
}
