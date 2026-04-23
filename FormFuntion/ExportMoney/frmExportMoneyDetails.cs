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

namespace MonthlyExpense.FormFuntion.ExportMoney
{
    public partial class frmExportMoneyDetails : Form
    {
        public ExportMoneyModel _modelMaster = new ExportMoneyModel();
        public frmExportMoneyDetails()
        {
            InitializeComponent();
        }

        private void frmExportMoneyDetails_Load(object sender, EventArgs e)
        {
            LoadTypeMoney();
            LoadData();
        }
        private void LoadTypeMoney()
        {
            var lstTypeMoney = SQLHelper.FindListByField<TypeMoneyModel>("MoneyType", 2);
            cboTypeMoney.Properties.DataSource = lstTypeMoney;
            cboTypeMoney.Properties.DisplayMember = "TypeName";
            cboTypeMoney.Properties.ValueMember = "ID";
        }
        private void LoadData()
        {
            if (_modelMaster.ID > 0) dpkDateExport.Value = _modelMaster.DateExport;
            nbrTotalMoney.Value = _modelMaster.TotalMoney ?? 0;
            txtDecription.Text = _modelMaster.Decription;
            cboTypeMoney.EditValue = _modelMaster.TypeMoneyID;
            cboMoneyType.SelectedIndex = _modelMaster.MethodExport;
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

                if (TextUtils.ToInt(cboMoneyType.SelectedIndex) <= 0)
                {
                    MessageBox.Show("Vui lòng chọn Loại Tiền!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                long oldTotalMoney = 0;
                if (_modelMaster.ID > 0) oldTotalMoney = _modelMaster.TotalMoney ?? 0;


                _modelMaster.TypeMoneyID = TextUtils.ToInt(cboTypeMoney.EditValue);
                _modelMaster.TotalMoney = TextUtils.ToLong(nbrTotalMoney.Value);
                _modelMaster.Decription = txtDecription.Text;
                _modelMaster.DateExport = dpkDateExport.Value;
                _modelMaster.MethodExport = cboMoneyType.SelectedIndex;

                if (_modelMaster.ID > 0) SQLHelper.Update<ExportMoneyModel>(_modelMaster);
                else SQLHelper.Insert<ExportMoneyModel>(_modelMaster);
                string query = string.Empty;


                // Update lại số tiền sau khi thêm + sửa
                if(_modelMaster.MethodExport == 1) query = $"UPDATE dbo.Config SET MoneyRemaining =  MoneyRemaining - ({_modelMaster.TotalMoney - oldTotalMoney})";
                else if (_modelMaster.MethodExport == 2) query = $"UPDATE dbo.Config SET TotalCash =  TotalCash - ({_modelMaster.TotalMoney - oldTotalMoney})";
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

        private void btnSaveNew_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (SaveData())
            {
                _modelMaster = new ExportMoneyModel();
                LoadData();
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
