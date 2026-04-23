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
    public partial class frmTypeMoneyDetails : Form
    {
        public TypeMoneyModel _modelMaster = new TypeMoneyModel();
        public frmTypeMoneyDetails()
        {
            InitializeComponent();
        }

        private void frmTypeMoneyDetails_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        private void LoadData()
        {
            txtTypeName.Text = _modelMaster.TypeName;
            cboMoneyType.SelectedIndex = _modelMaster.MoneyType ?? 0;
        }
        private bool SaveData()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTypeName.Text))
                {
                    MessageBox.Show("Vui lòng nhập Nhóm chi tiêu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                if (cboMoneyType.SelectedIndex <= 0)
                {
                    MessageBox.Show("Vui lòng Loại chi tiêu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                _modelMaster.TypeName = txtTypeName.Text;
                _modelMaster.MoneyType = cboMoneyType.SelectedIndex;

                if (_modelMaster.ID > 0) SQLHelper.Update<TypeMoneyModel>(_modelMaster);
                else SQLHelper.Insert<TypeMoneyModel>(_modelMaster);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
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
                _modelMaster = new TypeMoneyModel();
                LoadData();
            }
        }
    }
}
