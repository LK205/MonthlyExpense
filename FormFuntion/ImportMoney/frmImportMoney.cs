using MonthlyExpense.Common;
using MonthlyExpense.FormFuntion.ImportMoney;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace MonthlyExpense.FormFuntion
{
    public partial class frmImportMoney : Form
    {
        public frmImportMoney()
        {
            InitializeComponent();
        }

        private void frmInportMoney_Load(object sender, EventArgs e)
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

            LoadTypeMoney();
            LoadData();
        }

        private void LoadTypeMoney()
        {
            List<TypeMoneyModel> lstTypeMoney = SQLHelper.FindListByField<TypeMoneyModel>("MoneyType", 1);
            lstTypeMoney.Insert(0, new TypeMoneyModel() { ID = 0, TypeName = "--Tất cả--" });
            cboTypeMoney.Properties.DataSource = lstTypeMoney;
            cboTypeMoney.Properties.DisplayMember = "TypeName";
            cboTypeMoney.Properties.ValueMember = "ID";

            cboTypeMoney.EditValue = 0;
        }

        private void btnSeach_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            DateTime dateStart = dpkFromDate.Value;
            DateTime dateEnd = dpkToDate.Value;
            int typeMoneyID = TextUtils.ToInt(cboTypeMoney.EditValue);

            DataTable dt = SQLHelper.GetDataTableFromProcedures("spGetAllImportMoney",
                                                                new string[] { "@DateStart", "@DateEnd", "@TypeMoneyID" },
                                                                new object[] { dateStart.ToString("yyyy-MM-dd 00:00:00"), dateEnd.ToString("yyyy-MM-dd 23:59:59"), typeMoneyID });

            grdData.DataSource = dt;
            grvData.RefreshData();
        }

        private void btnAdd_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frmImportMoneyDetail frm = new frmImportMoneyDetail();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void barLargeButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            int importID = TextUtils.ToInt(grvData.GetFocusedRowCellValue(colID));
            frmImportMoneyDetail frm = new frmImportMoneyDetail();
            frm._modelMaster = SQLHelper.FindByID<ImportMoneyModel>(importID);
            if (frm._modelMaster.ID <= 0)
            {
                MessageBox.Show("Không tìm thấy chi tiêu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btnDelete_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            int importID = TextUtils.ToInt(grvData.GetFocusedRowCellValue(colID));
            DialogResult dialog = MessageBox.Show("Bạn có chắc chắn muốn xóa chi tiêu này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialog != DialogResult.Yes) return;
            
            ImportMoneyModel model = SQLHelper.FindByID<ImportMoneyModel>(importID);
            if (model.ID <= 0) return;


            // Cập nhật tiền còn lại trong bảng Config
            string query = $"UPDATE dbo.Config SET MoneyRemaining =  MoneyRemaining - ({model.TotalMoney}); DELETE ImportMoney WHERE ID = {model.ID};";
            SQLHelper.ExecuteQuery(query);
            SQLHelper.DeleteByID<ImportMoneyModel>(importID);
            MessageBox.Show("Xóa thu nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            
            LoadData();
        }
    }
}
