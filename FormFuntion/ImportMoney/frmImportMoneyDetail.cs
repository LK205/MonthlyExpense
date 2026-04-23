using MonthlyExpense.Common;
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

namespace MonthlyExpense.FormFuntion.ImportMoney
{
    public partial class frmImportMoneyDetail : Form
    {
        public ImportMoneyModel _modelMaster = new ImportMoneyModel();
        public frmImportMoneyDetail()
        {
            InitializeComponent();
        }

        private void frmImportMoneyDetail_Load(object sender, EventArgs e)
        {

            LoadTypeMoney();
            LoadDataDetail();
        }
        private void LoadTypeMoney()
        {
            var lstTypeMoney = SQLHelper.FindListByField<TypeMoneyModel>("MoneyType", 1);
            cboTypeMoney.Properties.DataSource = lstTypeMoney;
            cboTypeMoney.Properties.DisplayMember = "TypeName";
            cboTypeMoney.Properties.ValueMember = "ID";
        }

        private void LoadDataDetail()
        {
            if (_modelMaster.ID > 0) dpkDateImport.Value = _modelMaster.DateImport;
            nbrTotalMoney.Value = _modelMaster.TotalMoney ?? 0;
            txtDecription.Text = _modelMaster.Decription;
            cboTypeMoney.EditValue = _modelMaster.TypeMoneyID;
        }

        private bool SaveData()
        {
            try
            {
                if (TextUtils.ToInt(cboTypeMoney.EditValue) <= 0)
                {
                    MessageBox.Show("Vui lòng chọn loại chi tiêu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                if (TextUtils.ToInt(nbrTotalMoney.Value) <= 0)
                {
                    MessageBox.Show("Vui lòng nhập tổng tiền!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                long oldTotalMoney = 0;
                if (_modelMaster.ID > 0) oldTotalMoney = _modelMaster.TotalMoney ?? 0;


                _modelMaster.TypeMoneyID = TextUtils.ToInt(cboTypeMoney.EditValue);
                _modelMaster.TotalMoney = TextUtils.ToLong(nbrTotalMoney.Value);
                _modelMaster.Decription = txtDecription.Text;
                _modelMaster.DateImport = dpkDateImport.Value;

                if (_modelMaster.ID > 0) SQLHelper.Update<ImportMoneyModel>(_modelMaster);
                else  SQLHelper.Insert<ImportMoneyModel>(_modelMaster);


                // Cập nhật tiền còn lại trong bảng Config
                string query = $"UPDATE dbo.Config SET MoneyRemaining =  MoneyRemaining + ({_modelMaster.TotalMoney - oldTotalMoney})";
                SQLHelper.ExecuteQuery(query);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }



            return true;
        }
        private void btnSave_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (SaveData())
            {
                this.DialogResult = DialogResult.OK;
            }
        }

        private void barLargeButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (SaveData())
            {
                _modelMaster = new ImportMoneyModel();
                LoadDataDetail();
            }
        }

        private void btnAddType_Click(object sender, EventArgs e)
        {
            frmTypeMoneyDetails frm = new frmTypeMoneyDetails();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadTypeMoney();
            }
        }
    }
}
