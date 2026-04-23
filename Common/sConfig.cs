using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Net;
using System.Runtime;
using System.Windows.Forms;
using MonthlyExpense.Model;

namespace MonthlyExpense.Common
{
    public static class sConfig
    {
        public static string connectionString = string.Empty;
        public static string Domain = string.Empty;
        public static string FolderPath = string.Empty;
        public static string CreatedBy = "CreatedBy";
        public static string CreatedDate = "CreatedDate";
        public static string UpdatedBy = "UpdatedBy";
        public static string UpdatedDate = "UpdatedDate";

        public static (string, string, string, string, string) ReadSQLConnectionString()
        {
            string settingsFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");
            try
            {
                if (!File.Exists(settingsFilePath))
                    throw new FileNotFoundException("Không tìm thấy file cấu hình");

                string jsonString = File.ReadAllText(settingsFilePath);
                var settings = JsonConvert.DeserializeObject<UserSetting>(jsonString);
                if (settings == null)
                    throw new InvalidOperationException("Không thể phân tích nội dung file cấu hình.");

                connectionString = $"Server={settings.ServerName};Database={settings.DatabaseName};User Id={settings.UserName};Password={settings.Password};{settings.Extra}";
                return (settings.ServerName, settings.DatabaseName, settings.UserName, settings.Password, settings.Extra);
            }
            catch (Exception ex)
            {
                sLogs.Write("ReadSQLConnectionString: Lỗi - " + ex.ToString());
                MessageBox.Show("Error: " + ex.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }

        public static bool TestSQLConnection()
        {
            try
            {
                ReadSQLConnectionString();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                sLogs.Write("TestSQLConnection: Lỗi kết nối - " + ex.ToString());
                MessageBox.Show("Lỗi kết nối: " + ex.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

    }
}