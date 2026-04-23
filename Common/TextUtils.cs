using DevExpress;
using DevExpress.Data;
using DevExpress.Utils;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
namespace MonthlyExpense.Common
{
    public static class TextUtils
    {

        public static DateTime MIN_DATE = new DateTime(1950, 1, 1);
        public static DateTime DATE;

        public static string Caption = "THÔNG BÁO";
        public static bool IsLock = false;

        public static DateTime ToDate(string date)
        {
            try
            {
                try
                {
                    return DateTime.Parse(date, new CultureInfo("en-US", true));
                }
                catch
                {
                    return DateTime.Parse(date, new CultureInfo("fr-FR", true));
                }
            }
            catch
            {
                return TextUtils.MIN_DATE;
            }
        }
        public static DateTime ToDate1(string date)
        {
            try
            {
                try
                {
                    return DateTime.Parse(date, new CultureInfo("vi-VN", true));
                }
                catch
                {
                    return DateTime.Parse(date, new CultureInfo("fr-FR", true));
                }
            }
            catch
            {
                return TextUtils.MIN_DATE;
            }
        }
        public static DateTime ToDateSQL(string date)
        {
            try
            {
                try
                {
                    DateTime newDate = DateTime.Parse(date, new CultureInfo("vi-VN", true));
                    if (!IsValidSqlDate(newDate))
                    {
                        return TextUtils.MIN_DATE;
                    }
                    return newDate;
                }
                catch
                {
                    DateTime newDate = DateTime.Parse(date, new CultureInfo("fr-FR", true));
                    if (!IsValidSqlDate(newDate))
                    {
                        return TextUtils.MIN_DATE;
                    }
                    return newDate;
                }
            }
            catch
            {
                return TextUtils.MIN_DATE;
            }
        }

        public static bool IsValidFormat(string input)
        {
            string value = ToString(input);
            if (string.IsNullOrEmpty(value)) return false;
            // Chỉ cho phép định dạng số/số, ví dụ: 2/12, 22/22, 1/1
            string pattern = @"^\d{1,2}/\d{1,2}$";
            return Regex.IsMatch(value, pattern);
        }

        private static bool IsValidSqlDate(DateTime date)
        {
            return date >= new DateTime(1753, 1, 1) && date <= new DateTime(9999, 12, 31);
        }
        public static DateTime? ToDate1Null(string date)
        {
            try
            {
                try
                {
                    return DateTime.Parse(date, new CultureInfo("vi-VN", true));
                }
                catch
                {
                    return DateTime.Parse(date, new CultureInfo("fr-FR", true));
                }
            }
            catch
            {
                return null;
            }
        }
        public static DateTime ToDate3(object x)
        {
            string date = "";
            if (x != null)
            {
                date = x.ToString();
            }
            try
            {
                try
                {
                    return DateTime.Parse(date, new CultureInfo("vi-VN", true));
                }
                catch
                {
                    return DateTime.Parse(date, new CultureInfo("fr-FR", true));

                }
            }
            catch (Exception)
            {
                return TextUtils.MIN_DATE;
            }
        }

        public static DateTime? ToDate4(object x)
        {
            string date = "";
            DateTime? value = new DateTime?();
            if (x != null)
            {
                date = x.ToString();
            }
            try
            {
                try
                {
                    return value = DateTime.Parse(date, new CultureInfo("vi-VN", true));
                }
                catch
                {
                    return value = DateTime.Parse(date, new CultureInfo("fr-FR", true));

                }
            }
            catch (Exception)
            {
                return value;
            }
        }
        public static string ToList(ArrayList list, string c)
        {
            StringBuilder result = new StringBuilder();
            foreach (object item in list)
            {
                result.Append(item.ToString() + c);
            }
            string r = result.ToString();
            return r.Length > 1 ? r.Substring(0, result.Length - c.Length) : "";
        }

        public static string ToListWithComma(ArrayList list)
        {
            return ToList(list, ", ");
        }

        public static int ToInt(object x)
        {
            try
            {
                return Convert.ToInt32(x);
            }
            catch
            {
                return 0;
            }
        }

        public static long ToLong(object x)
        {
            try
            {
                return Convert.ToInt64(x);
            }
            catch
            {
                return 0;
            }
        }
        public static bool ToBoolean(object x)
        {
            try
            {
                return Convert.ToBoolean(x);
            }
            catch
            {
                return false;
            }
        }
        public static string ToString(object x)
        { 
            if (x != null)
            {
                return x.ToString().Trim();
            }
            return "";
        }
        public static Decimal ToDecimal(object x)
        {
            try
            {
                return Convert.ToDecimal(x);
            }
            catch
            {
                return 0;
            }
        }

        public static DateTime GetFirstDayOfCurrentMonth()
        {
            DateTime now = DateTime.Now;
            return new DateTime(now.Year, now.Month, 1);
        }
        public static DateTime GetLastDayOfCurrentMonth()
        {
            DateTime firstDay = GetFirstDayOfCurrentMonth();
            return firstDay.AddMonths(1).AddDays(-1);
        }

        /// <summary>
        /// Mở form có check sự tồn tại của nó
        /// </summary>
        /// <param name="frm">tên form</param>
        //public static void OpenForm(_Forms frm)
        //{
        //    _Forms _frmShow = (_Forms)Application.OpenForms[frm.Name];
        //    if (_frmShow == null)
        //    {
        //        _frmShow = frm;
        //    }
        //    else
        //        frm.Dispose();

        //    _frmShow.Show();
        //    if (_frmShow.WindowState == FormWindowState.Minimized)
        //        _frmShow.WindowState = _frmShow.VisibleFormState;
        //    _frmShow.Activate();
        //}

        //public static void OpenChildForm(_Forms frm, Form parentForm)
        //{
        //    _Forms frmShow = (_Forms)Application.OpenForms[frm.Name];
        //    if (frmShow == null)
        //    {
        //        frmShow = frm;
        //        frmShow.MdiParent = parentForm;
        //    }
        //    else
        //    {
        //        if (frmShow.Text == frm.Text)
        //        {
        //            frm.Dispose();
        //        }
        //        else
        //        {
        //            frmShow = frm;
        //            frmShow.MdiParent = parentForm;
        //        }
        //    }

        //    frmShow.Show();
        //    if (frmShow.WindowState == FormWindowState.Minimized)
        //        frmShow.WindowState = frmShow.VisibleFormState;
        //    frmShow.Activate();
        //}

        //public static void ShowForm(_Forms frm, Form parentForm)
        //{
        //    frm.MdiParent = parentForm;

        //    frm.Show();
        //    if (frm.WindowState == FormWindowState.Minimized)
        //        frm.WindowState = frm.VisibleFormState;
        //    frm.Activate();
        //}

        public static void SetNumericUpDown(NumericUpDown nm, object obj)
        {
            try
            {
                int value = ToInt(obj);
                Action setValue = () =>
                {
                    if (value > 0)
                    {
                        nm.Value = value;
                    }
                    else
                    {
                        nm.Value = 0;
                        nm.Text = "";
                    }
                };

                if (nm.InvokeRequired)
                    nm.Invoke(setValue);
                else
                    setValue();
            }
            catch (Exception)
            {
            }
        }

        public static void SetLabelInvoke(Label label, string text)
        {
            if (label.InvokeRequired)
            {
                label.Invoke(new Action(() => label.Text = text));
            }
            else
            {
                label.Text = text;
            }
        }
        public static void SetLabelInvoke2(Label label, string text)
        {
            if (label.InvokeRequired)
            {
                label.Invoke(new Action(() =>
                {
                    label.Text = (label.Text == "" ? "" : (label.Text + ", ")) + text;
                }));
            }
            else
            {
                label.Text = (label.Text == "" ? "" : (label.Text + ", ")) + text;
            }
        }

        public static void SetComboBoxInvoke(ComboBox combobox, object obj)
        {
            if (combobox.InvokeRequired)
            {
                combobox.Invoke(new Action(() =>
                {
                    combobox.Items.Add(obj);
                }));
            }
            else
            {
                combobox.Items.Add(obj);
            }
        }

        public static string GetTextInvoke(DevExpress.XtraEditors.TextEdit txt)
        {
            try
            {
                if (txt.InvokeRequired)
                {
                    return (string)txt.Invoke(new Func<string>(() =>
                    {
                        return txt.Text.Trim();
                    }));
                }
                else
                {
                    return txt.Text.Trim();
                }
            }
            catch (Exception)
            {
                return "";
            }
        }
        public static void SetTextInvoke(DevExpress.XtraEditors.TextEdit txt, string value)
        {
            try
            {
                if (txt.InvokeRequired)
                {
                    txt.Invoke(new Action(() =>
                    {
                        txt.Text = value;
                    }));
                }
                else
                {
                    txt.Text = value;
                }

            }
            catch (Exception)
            {
            }
        }

        public static void ShowToolTip(string text)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(text)) return;

                ToolTipController toolTip = new ToolTipController();
                toolTip.Appearance.ForeColor = Color.Red;
                toolTip.Appearance.BackColor = Color.Black;
                toolTip.ShowHint(text, Cursor.Position);
            }
            catch (Exception)
            {
            }
        }

        public static DataTable ExcelToDatatableNoHeader(string filename, string sheetName)
        {
            OleDbConnectionStringBuilder sbConnection = new OleDbConnectionStringBuilder();
            String strExtendedProperties = String.Empty;
            sbConnection.DataSource = filename;
            if (Path.GetExtension(filename).Equals(".xls"))//for 97-03 Excel file
            {
                sbConnection.Provider = "Microsoft.Jet.OLEDB.4.0";
                strExtendedProperties = "Excel 8.0;HDR=No;IMEX=1";//HDR=ColumnHeader,IMEX=InterMixed
            }
            else //if (Path.GetExtension(filename).Equals(".xlsx"))  //for 2007 Excel file
            {
                sbConnection.Provider = "Microsoft.ACE.OLEDB.12.0";
                strExtendedProperties = "Excel 12.0;HDR=No;IMEX=1";
            }
            sbConnection.Add("Extended Properties", strExtendedProperties);
            OleDbConnection conn = new OleDbConnection(sbConnection.ToString());
            DataTable dt = new DataTable();
            try
            {
                conn.Open();

                //OleDbDataAdapter da = new OleDbDataAdapter("SELECT * FROM [" + ListSheetInExcel(filename)[0] + "$]", conn);
                OleDbDataAdapter da = new OleDbDataAdapter("SELECT * FROM [" + sheetName.Replace("'", "") + "$]", conn);
                DataSet ds = new DataSet();
                da.Fill(ds);
                dt = ds.Tables[0];
            }
            catch (Exception ex)
            {
            }
            finally
            {
                conn.Close();
            }

            return dt;
        }

    }
}