using MonthlyExpense.FormFuntion;
using MonthlyExpense.FormFuntion.ExportMoney;
using MonthlyExpense.FormFuntion.TypeMoney;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MonthlyExpense
{
    public partial class frmMain : System.Windows.Forms.Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            DateTime currentDate = DateTime.Now;
            if (currentDate.Day <= 10)
            {
                dpkToDate.Value = new DateTime(currentDate.Year, currentDate.Month, 10);
                dpkFromDate.Value = dpkToDate.Value.AddMonths(-1).AddDays(1);
            }
            else
            {
                dpkFromDate.Value = new DateTime(currentDate.Year, currentDate.Month, 11);
                dpkToDate.Value = dpkFromDate.Value.AddMonths(1).AddDays(-1);
            }

        }

        #region Button Function
        private void btnExportMoney_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmExportMoney frm = new frmExportMoney();
            frm.ShowDialog();
        }

        private void btnImportMoney_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmImportMoney frm = new frmImportMoney();
            frm.ShowDialog();
        }

        private void btnGroupMoney_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmTypeMoney frm = new frmTypeMoney();
            frm.ShowDialog();
        }


        #endregion
        private void btnChangePassword_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmLogin frm = new frmLogin();
            frm.Text = "Đổi mật khẩu";
            frm._type = 1;
            if(frm.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnChangeCash_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmLogin frm = new frmLogin();
            frm.Text = "Đổi tiền mặt";
            frm._type = 2;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("Đổi tiền mặt thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
