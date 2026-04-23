using MonthlyExpense.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MonthlyExpense.FormFuntion.TypeMoney
{
    public partial class frmTypeMoney : Form
    {
        public frmTypeMoney()
        {
            InitializeComponent();
        }

        private void frmTypeMoney_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            DataTable dt = SQLHelper.GetDataTableFromProcedures("spGetAllTypeMoney", new string[] { "@MoneyType" }, new object[] {0});
            grdData.DataSource = dt;
        }

        private void btnAdd_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmTypeMoneyDetails frm = new frmTypeMoneyDetails();
            if(frm.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void barLargeButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            int modelID = TextUtils.ToInt(grvData.GetFocusedRowCellValue("ID"));
            frmTypeMoneyDetails frm = new frmTypeMoneyDetails();
            frm._modelMaster = SQLHelper.FindByID<TypeMoneyModel>(modelID);
            if (frm._modelMaster.ID <= 0)
            {
                MessageBox.Show("Không tìm thấy Nhóm chi tiêu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }
    }
}
