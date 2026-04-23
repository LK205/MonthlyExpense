using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;

namespace MonthlyExpense.Common
{
    public partial class SQLHelper
    {
        static DateTime _minDate = new DateTime(1900, 01, 01);
        public static string ConnectionString = sConfig.connectionString;
        public static int Timeout = 2000;

        #region CONSTRUCTORS
        /// <summary>
        /// Hàm khởi tạo mặc định
        /// </summary>
        public SQLHelper()
        {
        }

        /// <summary>
        /// Hàm khởi tạo với chuỗi kết nối
        /// </summary>
        /// <param name="connectionString">Chuỗi kết nối SQL Server</param>
        public SQLHelper(string connectionString)
        {
            ConnectionString = connectionString;
        }
        #endregion

        #region PROCEDURE

        /// <summary>
        /// Gọi store procedure và trả về 1 model
        /// </summary>
        /// <typeparam name="T">Kiểu model</typeparam>
        /// <param name="procedureName">Tên procedure</param>
        /// <param name="paramName">Tên các tham số</param>
        /// <param name="paramValue">Giá trị các tham số</param>
        /// <returns>Model T</returns>
        public static T ProcedureToModel<T>(string procedureName, string[] paramName, object[] paramValue) where T : new()
        {
            T model = new T();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand(procedureName, conn);
                    cmd.CommandTimeout = Timeout;
                    cmd.CommandType = CommandType.StoredProcedure;
                    if (paramName != null)
                    {
                        for (int i = 0; i < paramName.Length; i++)
                        {
                            SqlParameter sqlParam = new SqlParameter(paramName[i], paramValue[i] ?? DBNull.Value);
                            cmd.Parameters.Add(sqlParam);
                        }
                    }

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    model = reader.MapToSingle<T>();
                }
                catch (Exception e)
                {
                    throw new Exception(e.ToString());
                }
                finally
                {
                    conn.Close();
                }
            }
            return model;
        }

        /// <summary>
        /// Gọi store procedure và trả về danh sách model
        /// </summary>
        /// <typeparam name="T">Kiểu model</typeparam>
        /// <param name="procedureName">Tên procedure</param>
        /// <param name="paramName">Tên các tham số</param>
        /// <param name="paramValue">Giá trị các tham số</param>
        /// <returns>Danh sách model</returns>
        public static List<T> ProcedureToList<T>(string procedureName, string[] paramName, object[] paramValue) where T : new()
        {
            List<T> lst = new List<T>();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand(procedureName, conn);
                    cmd.CommandTimeout = Timeout;
                    cmd.CommandType = CommandType.StoredProcedure;
                    if (paramName != null)
                    {
                        for (int i = 0; i < paramName.Length; i++)
                        {
                            SqlParameter sqlParam = new SqlParameter(paramName[i], paramValue[i] ?? DBNull.Value);
                            cmd.Parameters.Add(sqlParam);
                        }
                    }

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    lst = reader.MapToList<T>();
                }
                catch (Exception e)
                {
                    // Xử lý ngoại lệ ở đây nếu cần
                }
                finally
                {
                    conn.Close();
                }
            }
            return lst;
        }

        /// <summary>
        /// Lấy dữ liệu dưới dạng DataTable từ stored procedure
        /// </summary>
        /// <param name="procedureName">Tên procedure</param>
        /// <param name="paramName">Tên các tham số</param>
        /// <param name="paramValue">Giá trị các tham số</param>
        /// <returns>DataTable</returns>
        public static DataTable GetDataTableFromProcedures(string procedureName, string[] paramName, object[] paramValue)
        {
            DataTable table = new DataTable();
            using (SqlConnection sqlConnection = new SqlConnection(ConnectionString))
            {
                sqlConnection.Open();
                try
                {
                    SqlCommand sqlCommand = new SqlCommand(procedureName, sqlConnection);
                    sqlCommand.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);

                    DataSet dataSet = new DataSet();
                    if (paramName != null)
                    {
                        for (int i = 0; i < paramName.Length; i++)
                        {
                            SqlParameter sqlParam = new SqlParameter(paramName[i], paramValue[i] ?? DBNull.Value);
                            sqlCommand.Parameters.Add(sqlParam);
                        }
                    }

                    sqlDataAdapter.Fill(dataSet);

                    table = dataSet.Tables[0];
                }
                catch (SqlException e)
                {
                    throw new Exception(e.ToString());
                }
                finally
                {
                    sqlConnection.Close();
                }
            }
            return table;
        }

        /// <summary>
        /// Lấy dữ liệu dưới dạng DataSet từ stored procedure
        /// </summary>
        /// <param name="procedureName">Tên procedure</param>
        /// <param name="paramName">Tên các tham số</param>
        /// <param name="paramValue">Giá trị các tham số</param>
        /// <returns>DataSet</returns>
        public static DataSet GetDataSetFromSP(string procedureName, string[] paramName, object[] paramValue)
        {
            DataSet dataSet = new DataSet();
            using (SqlConnection sqlConnection = new SqlConnection(ConnectionString))
            {
                try
                {
                    sqlConnection.Open();

                    SqlCommand sqlCommand = new SqlCommand(procedureName, sqlConnection);
                    sqlCommand.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);

                    if (paramName != null)
                    {
                        for (int i = 0; i < paramName.Length; i++)
                        {
                            SqlParameter sqlParam = new SqlParameter(paramName[i], paramValue[i] ?? DBNull.Value);
                            sqlCommand.Parameters.Add(sqlParam);
                        }
                    }
                    sqlDataAdapter.Fill(dataSet);
                }
                catch (SqlException e)
                {
                    throw new Exception(e.ToString());
                }
                finally
                {
                    sqlConnection.Close();
                }
            }
            return dataSet;
        }
        #endregion

        #region ExecuteQuery

        /// <summary>
        /// Thực thi câu truy vấn SQL
        /// </summary>
        /// <param name="sqlQuery">Câu truy vấn</param>
        /// <returns>1 nếu thành công, -1 nếu lỗi</returns>
        public static int ExecuteQuery(string sqlQuery)
        {
            try
            {
                using (SqlConnection c = new SqlConnection(ConnectionString))
                {
                    c.Open();
                    using (SqlCommand cmd = new SqlCommand(sqlQuery, c))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
                return 1;
            }
            catch (Exception)
            {
                return -1;
            }
        }


        public static List<T> ExecuteQueryToList<T>(string sqlQuery) where T : new()
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                List<T> lst = new List<T>();
                T model = new T();
                try
                {
                    SqlCommand cmd = new SqlCommand(sqlQuery, conn);
                    cmd.CommandTimeout = Timeout;
                    cmd.CommandType = CommandType.Text;
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    lst = reader.MapToList<T>();
                }
                catch (Exception)
                {
                }
                finally
                {
                    conn.Close();
                }
                return lst;
            }
        }
        /// <summary>
        /// Xóa bản ghi theo điều kiện
        /// </summary>
        /// <param name="table">Bảng</param>
        /// <param name="field">Trường</param>
        /// <param name="value">Giá trị</param>
        /// <returns>1 nếu thành công, 0 nếu lỗi</returns>
        public static int ExecuteDeleteQuery(string table, string field, object value)
        {
            try
            {
                string sqlQuery = string.Format(@"delete from {0} where {1} = {2}", table, field, value);
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    SqlCommand cmd = new SqlCommand();
                    con.Open();
                    cmd.Connection = con;
                    cmd.CommandText = sqlQuery;
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                return 1;
            }
            catch (Exception)
            {
                return 0;
            }
        }

        /// <summary>
        /// Lấy dữ liệu bảng bằng câu SQL
        /// </summary>
        /// <param name="sqlQuery">Câu truy vấn</param>
        /// <returns>DataTable</returns>
        public static DataTable GetTableData(string sqlQuery)
        {
            DataSet ds = new DataSet();
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter(sqlQuery, con);
                    con.Open();
                    da.Fill(ds);
                    dt = ds.Tables[0];
                    con.Close();
                }
            }
            catch (Exception)
            {
                //MessageBox.Show(ex.Message);
            }

            return dt;
        }
        #endregion

        #region SELECT

        /// <summary>
        /// Lấy tất cả dữ liệu của một bảng
        /// </summary>
        /// <typeparam name="T">Kiểu model</typeparam>
        /// <returns>Danh sách model</returns>
        public static List<T> FindAll<T>() where T : new()
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                List<T> lst = new List<T>();
                T model = new T();
                Type type = model.GetType();
                string tableName = type.Name.EndsWith("Model") ? type.Name.Replace("Model", "") : type.Name;
                try
                {
                    string sql = string.Format("SELECT * FROM [{0}]", tableName);
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.CommandTimeout = Timeout;
                    cmd.CommandType = CommandType.Text;
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    lst = reader.MapToList<T>();
                }
                catch (Exception)
                {
                }
                finally
                {
                    conn.Close();
                }
                return lst;
            }
        }

        /// <summary>
        /// Lấy 1 dòng theo ID
        /// </summary>
        /// <typeparam name="T">Kiểu model</typeparam>
        /// <param name="id">ID</param>
        /// <returns>Model</returns>
        public static T FindByID<T>(Int64 id) where T : new()
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                T model = new T();
                Type type = model.GetType();
                string tableName = type.Name.EndsWith("Model") ? type.Name.Replace("Model", "") : type.Name;

                try
                {
                    string sql = string.Format("SELECT TOP 1 * FROM [{0}] WHERE ID = {1}", tableName, id);
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.CommandTimeout = Timeout;
                    cmd.CommandType = CommandType.Text;
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    model = reader.MapToSingle<T>();
                }
                catch (Exception e)
                {
                    throw new Exception(e.ToString());
                }
                finally
                {
                    conn.Close();
                }
                return model;
            }
        }

        /// <summary>
        /// Lấy danh sách model theo List ID
        /// </summary>
        /// <typeparam name="T">Kiểu model</typeparam>
        /// <param name="_ids">Danh sách ID</param>
        /// <returns>Danh sách model</returns>
        public static List<T> FindByListID<T>(List<int> _ids) where T : new()
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                List<T> lst = new List<T>();
                if (_ids.Count == 0) return lst;
                T model = new T();
                Type type = model.GetType();
                string tableName = type.Name.EndsWith("Model") ? type.Name.Replace("Model", "") : type.Name;

                try
                {
                    string sql = string.Format("SELECT * FROM [{0}] WHERE ID IN ({1})", tableName, string.Join(", ", _ids));
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandTimeout = Timeout;
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    lst = reader.MapToList<T>();
                    reader.Close();
                }
                catch (Exception e)
                {
                    throw new Exception(e.ToString());
                }
                finally
                {
                    conn.Close();
                }
                return lst;
            }
        }

        /// <summary>
        /// Lấy 1 dòng theo trường chỉ định
        /// </summary>
        public static T FindByField<T>(string fieldName, object value) where T : new()
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                T model = new T();
                Type type = model.GetType();
                string tableName = type.Name.EndsWith("Model") ? type.Name.Replace("Model", "") : type.Name;
                try
                {
                    string sql = string.Format("SELECT TOP 1 * FROM [{0}] WHERE [{1}] = @value", tableName, fieldName);
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandTimeout = Timeout;
                    cmd.Parameters.AddWithValue("@value", value ?? DBNull.Value);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    model = reader.MapToSingle<T>();
                    reader.Close();
                }
                catch (Exception e)
                {
                    throw new Exception(e.ToString());
                }
                finally
                {
                    conn.Close();
                }
                return model;
            }
        }

        public static List<T> FindListByField<T>(string fieldName, object value) where T : new()
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                List<T> lst = new List<T>();
                T model = new T();
                Type type = model.GetType();
                string tableName = type.Name.EndsWith("Model") ? type.Name.Replace("Model", "") : type.Name;
                try
                {
                    string sql = string.Format("SELECT * FROM [{0}] WHERE [{1}] = @value", tableName, fieldName);
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandTimeout = Timeout;
                    cmd.Parameters.AddWithValue("@value", value ?? DBNull.Value);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    lst = reader.MapToList<T>();
                    reader.Close();
                }
                catch (Exception e)
                {
                    throw new Exception(e.ToString());
                }
                finally
                {
                    conn.Close();
                }
                return lst;
            }
        }

        /// <summary>
        /// Lấy danh sách theo biểu thức
        /// </summary>
        public static List<T> FindByExpression<T>(Expression exp) where T : new()
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                List<T> lst = new List<T>();
                T model = new T();
                Type type = model.GetType();
                try
                {
                    string sql = SQLSelect(type.Name, exp);
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandTimeout = Timeout;
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    lst = reader.MapToList<T>();
                    reader.Close();
                }
                catch (Exception e)
                {
                    throw new Exception(e.ToString());
                }
                finally
                {
                    conn.Close();
                }
                return lst;
            }
        }
        public static List<T> FindByExpression<T>(List<T> list, Expression exp) where T : new()
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                List<T> lst_result = new List<T>();
                T model = new T();
                Type type = model.GetType();
                try
                {
                    string sql = SQLSelect(type.Name, exp);
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandTimeout = Timeout;
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    lst_result = reader.MapToList<T>();
                    reader.Close();
                }
                catch (Exception e)
                {
                    throw new Exception(e.ToString());
                }
                finally
                {
                    conn.Close();
                }
                return lst_result;
            }
        }
        public static List<T> FindDuplicatesByFieldBatch<T>(List<T> models, int batchSize = 500, params string[] keyFields) where T : new()
        {
            if (models == null || models.Count == 0 || keyFields == null || keyFields.Length == 0)
                return new List<T>();
            List<T> listResult = new List<T>();
            for (int i = 0; i < models.Count; i += batchSize)
            {
                var batch = models.Skip(i).Take(batchSize).ToList();
                var result = FindDuplicatesByField(batch, keyFields);

                if (result != null && result.Count > 0)
                {
                    listResult.AddRange(result);
                }
            }
            return listResult;
        }
        public static List<T> FindDuplicatesByField<T>(List<T> list, params string[] keyFields) where T : new()
        {
            if (list == null || list.Count == 0 || keyFields == null || keyFields.Length == 0)
            {
                return new List<T>();
            }

            Type type = typeof(T);
            var props = keyFields.Select(f => type.GetProperty(f)).ToArray();

            // Build điều kiện WHERE ( (key1=a1 AND key2=b1) OR (key1=a2 AND key2=b2) ... )
            var whereClauses = new List<string>();
            foreach (var model in list)
            {
                var conditions = string.Join(" AND ", props.Select(p =>
                {
                    object val = p.GetValue(model);
                    if (val == null) return $"{p.Name} IS NULL";
                    if (val is string) return $"{p.Name} = N'{val.ToString().Replace("'", "''")}'";
                    if (val is DateTime dt) return $"{p.Name} = '{dt:yyyy-MM-dd HH:mm:ss}'";
                    return $"{p.Name} = {val}";
                }));
                whereClauses.Add("(" + conditions + ")");
            }
            string tableName = type.Name;
            string sql = $"SELECT * FROM [{tableName}] WHERE {string.Join(" OR ", whereClauses)}";

            List<T> result = new List<T>();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            result = reader.MapToList<T>();
                        }
                    }
                }
                catch (Exception)
                {
                }
                finally
                {
                    if (conn.State == ConnectionState.Open)
                        conn.Close();
                }
            }
            return result;
        }

        /// <summary>
        /// Thực thi SQL trả về 1 model
        /// </summary>
        public static T SqlToModel<T>(string sql) where T : new()
        {
            T model = new T();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.CommandTimeout = Timeout;
                    cmd.CommandType = CommandType.Text;
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    model = reader.MapToSingle<T>();
                }
                catch (Exception e)
                {
                    throw new Exception(e.ToString());
                }
                finally
                {
                    conn.Close();
                }
            }
            return model;
        }

        /// <summary>
        /// Thực thi SQL trả về danh sách model
        /// </summary>
        public static List<T> SqlToList<T>(string sql) where T : new()
        {
            List<T> lst = new List<T>();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.CommandTimeout = Timeout;
                    cmd.CommandType = CommandType.Text;

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    lst = reader.MapToList<T>();
                }
                catch (Exception e)
                {
                    throw new Exception(e.ToString());
                }
                finally
                {
                    conn.Close();
                }
            }
            return lst;
        }

        /// <summary>
        /// Thực thi SQL trả về giá trị duy nhất
        /// </summary>
        public static object ExecuteScalar(string sqlQuery)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandTimeout = Timeout;
                    con.Open();
                    cmd.Connection = con;
                    cmd.CommandText = sqlQuery;
                    object value = cmd.ExecuteScalar();
                    con.Close();
                    return value;
                }
            }
            catch (Exception)
            {
                return null;
            }
        }
        #endregion

        #region INSERT

        /// <summary>
        /// Thêm mới 1 model vào bảng
        /// </summary>
        public static ResultQuery Insert<T>(T model)
        {
            ResultQuery r = new ResultQuery();
            r.TotalRow = 1;
            Type type = model.GetType();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                try
                {
                    string sql = SQLInsert(model);
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandTimeout = Timeout;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql;

                    PropertyInfo[] pis = type.GetProperties();
                    for (int i = 0; i < pis.Length; i++)
                    {
                        SqlDbType dbType = ConvertToSQLType(pis[i].PropertyType);
                        object value = pis[i].GetValue(model, null);

                        if (!pis[i].Name.Equals("ID") && !pis[i].Name.Equals("iD"))
                        {
                            if (value != null)
                            {
                                if (pis[i].PropertyType.Equals(typeof(DateTime)) || pis[i].PropertyType.Equals(typeof(DateTime?)))
                                {
                                    if ((DateTime)value == DateTime.MinValue)
                                        value = _minDate;
                                    else
                                    {
                                        if (pis[i].Name == sConfig.CreatedDate)
                                        {
                                            cmd.Parameters.Add("@" + pis[i].Name, dbType).Value = DateTime.Now;
                                        }
                                        else
                                            cmd.Parameters.Add("@" + pis[i].Name, dbType).Value = value;
                                    }
                                }
                                else
                                {
                                    if (pis[i].Name == sConfig.CreatedBy)
                                    {
                                        cmd.Parameters.Add("@" + pis[i].Name, dbType).Value = "";
                                    }
                                    else
                                        cmd.Parameters.Add("@" + pis[i].Name, dbType).Value = value;
                                }
                            }
                            else
                            {
                                if (pis[i].PropertyType.Equals(typeof(DateTime?)))
                                {
                                    if (pis[i].Name == sConfig.CreatedDate)
                                    {
                                        cmd.Parameters.Add("@" + pis[i].Name, dbType).Value = DateTime.Now;
                                    }
                                    else
                                        cmd.Parameters.Add("@" + pis[i].Name, dbType).Value = DBNull.Value;
                                }
                                else
                                {
                                    if (pis[i].Name == sConfig.CreatedBy)
                                    {
                                        cmd.Parameters.Add("@" + pis[i].Name, dbType).Value = "";
                                    }
                                    else
                                        cmd.Parameters.Add("@" + pis[i].Name, dbType).Value = "";


                                }
                            }
                        }
                    }

                    conn.Open();
                    r.ID = Convert.ToInt32(cmd.ExecuteScalar());
                    r.IsSuccess = true;
                }
                catch (Exception ex)
                {
                    r.IsSuccess = false;
                    r.ErrorText = ex.ToString();
                }
                finally
                {
                    if (conn.State != ConnectionState.Closed) conn.Close();
                    conn.Dispose();
                }
                return r;
            }
        }

        public static ResultQuery Insert<T>(List<T> models)
        {
            ResultQuery r = new ResultQuery();
            if (models == null || models.Count == 0) return r;
            r.TotalRow = models.Count;

            Type type = typeof(T);
            string tableName = type.Name;
            PropertyInfo[] props = type.GetProperties();
            var insertProps = props.Where(p => !string.Equals(p.Name, "ID", StringComparison.OrdinalIgnoreCase)).ToList();

            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        foreach (var model in models)
                        {
                            string sql = SQLInsert(model);
                            using (SqlCommand cmd = conn.CreateCommand())
                            {
                                cmd.CommandTimeout = Timeout;
                                cmd.CommandType = CommandType.Text;
                                cmd.CommandText = sql;
                                cmd.Transaction = tran;

                                foreach (var prop in insertProps)
                                {
                                    object value = prop.GetValue(model, null);
                                    SqlDbType dbType = ConvertToSQLType(prop.PropertyType);

                                    if (!prop.Name.Equals("ID") && !prop.Name.Equals("iD"))
                                    {
                                        if (value != null)
                                        {
                                            if (prop.PropertyType.Equals(typeof(DateTime)) || prop.PropertyType.Equals(typeof(DateTime?)))
                                            {
                                                if ((DateTime)value == DateTime.MinValue)
                                                    value = _minDate;
                                                else
                                                {
                                                    if (prop.Name == sConfig.CreatedDate)
                                                    {
                                                        cmd.Parameters.Add("@" + prop.Name, dbType).Value = DateTime.Now;
                                                    }
                                                    else
                                                        cmd.Parameters.Add("@" + prop.Name, dbType).Value = value;
                                                }
                                            }
                                            else
                                            {
                                                if (prop.Name == sConfig.CreatedBy)
                                                {
                                                    cmd.Parameters.Add("@" + prop.Name, dbType).Value = "";
                                                }
                                                else
                                                    cmd.Parameters.Add("@" + prop.Name, dbType).Value = value;
                                            }
                                        }
                                        else
                                        {
                                            if (prop.PropertyType.Equals(typeof(DateTime?)))
                                            {
                                                if (prop.Name == sConfig.CreatedDate)
                                                {
                                                    cmd.Parameters.Add("@" + prop.Name, dbType).Value = DateTime.Now;
                                                }
                                                else
                                                    cmd.Parameters.Add("@" + prop.Name, dbType).Value = DBNull.Value;
                                            }
                                            else
                                            {
                                                if (prop.Name == sConfig.CreatedBy)
                                                {
                                                    cmd.Parameters.Add("@" + prop.Name, dbType).Value = "";
                                                }
                                                else
                                                    cmd.Parameters.Add("@" + prop.Name, dbType).Value = "";
                                            }
                                        }
                                    }
                                }

                                // Nếu muốn trả về toàn bộ ID: tạo 1 List<int> r.IDs
                                r.ID = Convert.ToInt32(cmd.ExecuteScalar());
                            }
                        }

                        r.IsSuccess = true;
                        tran.Commit();
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        r.IsSuccess = false;
                        r.ErrorText = ex.Message;
                    }
                    finally
                    {
                        if (conn.State != ConnectionState.Closed) conn.Close();
                        conn.Dispose();
                    }
                    return r;
                }
            }
        }

        public static ResultQuery InsertBatch<T>(List<T> models, int batchSize = 500)
        {
            ResultQuery r = new ResultQuery();
            if (models == null || models.Count == 0)
                return r;

            int totalInserted = 0;
            for (int i = 0; i < models.Count; i += batchSize)
            {
                var batch = models.Skip(i).Take(batchSize).ToList();
                var result = Insert(batch); // Gọi hàm Insert<T> đã tối ưu trước đó

                if (!result.IsSuccess)
                {
                    // Nếu 1 batch lỗi thì dừng lại, rollback batch đó, trả về lỗi luôn
                    r.IsSuccess = false;
                    r.ErrorText = $"Batch {i / batchSize + 1}: " + result.ErrorText;
                    r.TotalRow = 0;
                    return r;
                }
                totalInserted += batch.Count;
            }
            r.IsSuccess = true;
            r.TotalRow = totalInserted;
            return r;
        }


        /// <summary>
        /// Thêm mới model có ID là GUID
        /// </summary>
        public static ResultQuery InsertGuid<T>(T model)
        {
            ResultQuery r = new ResultQuery();
            r.TotalRow = 1;
            Type type = model.GetType();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                try
                {
                    string sql = SQLInsert_GuidID(model);
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandTimeout = Timeout;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql;

                    PropertyInfo[] pis = type.GetProperties();
                    for (int i = 0; i < pis.Length; i++)
                    {
                        SqlDbType dbType = ConvertToSQLType(pis[i].PropertyType);
                        object value = pis[i].GetValue(model, null);

                        if (value != null)
                        {
                            if (pis[i].PropertyType.Equals(typeof(DateTime)) || pis[i].PropertyType.Equals(typeof(DateTime?)))
                            {
                                if ((DateTime)value == DateTime.MinValue)
                                    value = _minDate;
                                else
                                {
                                    if (pis[i].Name == sConfig.CreatedDate)
                                    {
                                        cmd.Parameters.Add("@" + pis[i].Name, dbType).Value = DateTime.Now;
                                    }
                                    else
                                        cmd.Parameters.Add("@" + pis[i].Name, dbType).Value = value;
                                }
                            }
                            else
                            {
                                if (pis[i].Name == sConfig.CreatedBy)
                                {
                                    cmd.Parameters.Add("@" + pis[i].Name, dbType).Value = "";
                                }
                                else
                                    cmd.Parameters.Add("@" + pis[i].Name, dbType).Value = value;
                            }
                        }
                        else
                        {
                            if (pis[i].PropertyType.Equals(typeof(DateTime?)))
                            {
                                if (pis[i].Name == sConfig.CreatedDate)
                                {
                                    cmd.Parameters.Add("@" + pis[i].Name, dbType).Value = DateTime.Now;
                                }
                                else
                                    cmd.Parameters.Add("@" + pis[i].Name, dbType).Value = DBNull.Value;

                            }
                            else
                            {
                                if (pis[i].Name == sConfig.CreatedBy)
                                {
                                    cmd.Parameters.Add("@" + pis[i].Name, dbType).Value = "";
                                }
                                else
                                    cmd.Parameters.Add("@" + pis[i].Name, dbType).Value = "";
                            }
                        }
                    }
                    conn.Open();
                    cmd.ExecuteScalar();
                    r.IsSuccess = true;
                }
                catch (Exception ex)
                {
                    r.IsSuccess = false;
                    r.ErrorText = ex.ToString();
                }
                finally
                {
                    if (conn.State != ConnectionState.Closed) conn.Close();
                    conn.Dispose();
                }
                return r;
            }
        }
        #endregion

        #region UPDATE

        /// <summary>
        /// Cập nhật 1 model
        /// </summary>
        public static ResultQuery Update<T>(T model)
        {
            ResultQuery r = new ResultQuery();
            r.TotalRow = 0;
            Type type = model.GetType();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                try
                {
                    string sql = SQLUpdate(model);
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandTimeout = Timeout;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql;

                    PropertyInfo[] pis = type.GetProperties();
                    for (int i = 0; i < pis.Length; i++)
                    {
                        SqlDbType dbType = ConvertToSQLType(pis[i].PropertyType);
                        object value = pis[i].GetValue(model, null);

                        if (value != null)
                        {
                            if (pis[i].PropertyType.Equals(typeof(DateTime)) || pis[i].PropertyType.Equals(typeof(DateTime?)))
                            {
                                if ((DateTime)value == DateTime.MinValue)
                                    value = _minDate;
                                else
                                {
                                    if (pis[i].Name == sConfig.UpdatedDate)
                                    {
                                        cmd.Parameters.Add("@" + pis[i].Name, dbType).Value = DateTime.Now;
                                    }
                                    else
                                        cmd.Parameters.Add("@" + pis[i].Name, dbType).Value = value;
                                }
                            }
                            else
                            {
                                if (pis[i].Name == sConfig.UpdatedBy)
                                {
                                    cmd.Parameters.Add("@" + pis[i].Name, dbType).Value = "";
                                }
                                else
                                    cmd.Parameters.Add("@" + pis[i].Name, dbType).Value = value;
                            }
                        }
                        else
                        {
                            if (pis[i].PropertyType.Equals(typeof(DateTime?)))
                            {
                                if (pis[i].Name == sConfig.UpdatedDate)
                                {
                                    cmd.Parameters.Add("@" + pis[i].Name, dbType).Value = DateTime.Now;
                                }
                                else
                                    cmd.Parameters.Add("@" + pis[i].Name, dbType).Value = DBNull.Value;

                            }
                            else
                            {
                                if (pis[i].Name == sConfig.UpdatedBy)
                                {
                                    cmd.Parameters.Add("@" + pis[i].Name, dbType).Value = "";
                                }
                                else
                                    cmd.Parameters.Add("@" + pis[i].Name, dbType).Value = "";
                            }
                        }
                    }
                    conn.Open();
                    r.TotalRow = cmd.ExecuteNonQuery();
                    r.IsSuccess = true;
                }
                catch (Exception ex)
                {
                    r.IsSuccess = false;
                    r.ErrorText = ex.ToString();
                }
                finally
                {
                    if (conn.State != ConnectionState.Closed) conn.Close();
                    conn.Dispose();
                }
                return r;
            }
        }

        /// <summary>
        /// Cập nhật model theo GUID
        /// </summary>
        public static ResultQuery UpdateGuid<T>(T model)
        {
            ResultQuery r = new ResultQuery();
            r.TotalRow = 0;
            Type type = model.GetType();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                try
                {
                    string sql = SQLUpdate_GuidID(model);
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandTimeout = Timeout;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql;

                    PropertyInfo[] pis = type.GetProperties();
                    for (int i = 0; i < pis.Length; i++)
                    {
                        SqlDbType dbType = ConvertToSQLType(pis[i].PropertyType);
                        object value = pis[i].GetValue(model, null);

                        if (value != null)
                        {
                            if (pis[i].PropertyType.Equals(typeof(DateTime)) || pis[i].PropertyType.Equals(typeof(DateTime?)))
                            {
                                if ((DateTime)value == DateTime.MinValue)
                                {
                                    value = _minDate;
                                }
                                else
                                {
                                    if (pis[i].Name == sConfig.UpdatedDate)
                                    {
                                        cmd.Parameters.Add("@" + pis[i].Name, dbType).Value = DateTime.Now;
                                    }
                                    else
                                        cmd.Parameters.Add("@" + pis[i].Name, dbType).Value = value;
                                }
                            }
                            else
                            {
                                if (pis[i].Name == sConfig.UpdatedBy)
                                {
                                    cmd.Parameters.Add("@" + pis[i].Name, dbType).Value = "";
                                }
                                else
                                    cmd.Parameters.Add("@" + pis[i].Name, dbType).Value = value;
                            }
                        }
                        else
                        {
                            if (pis[i].PropertyType.Equals(typeof(DateTime?)))
                            {
                                if (pis[i].Name == sConfig.UpdatedDate)
                                {
                                    cmd.Parameters.Add("@" + pis[i].Name, dbType).Value = DateTime.Now;
                                }
                                else
                                    cmd.Parameters.Add("@" + pis[i].Name, dbType).Value = DBNull.Value;

                            }
                            else
                            {
                                if (pis[i].Name == sConfig.UpdatedBy)
                                {
                                    cmd.Parameters.Add("@" + pis[i].Name, dbType).Value = "";
                                }
                                else
                                    cmd.Parameters.Add("@" + pis[i].Name, dbType).Value = "";
                            }
                        }
                    }
                    conn.Open();
                    r.TotalRow = cmd.ExecuteNonQuery();
                    r.IsSuccess = true;
                }
                catch (Exception ex)
                {
                    r.IsSuccess = false;
                    r.ErrorText = ex.ToString();
                }
                finally
                {
                    if (conn.State != ConnectionState.Closed) conn.Close();
                    conn.Dispose();
                }
                return r;
            }
        }

        /// <summary>
        /// Cập nhật một số trường theo biểu thức
        /// </summary>
        public static ResultQuery UpdateFields<T>(Dictionary<object, object> fieldValues, Expression exp)
        {
            ResultQuery r = new ResultQuery();
            r.TotalRow = 1;
            Type type = typeof(T);
            string tableName = type.Name;
            tableName = tableName.EndsWith("Model") ? tableName.Replace("Model", "") : tableName;

            string setClause = string.Join(", ", fieldValues.Keys.Select(key => $"{key} = @{key}"));

            string query = $"UPDATE {tableName} SET {setClause} WHERE {exp.ToString()}";

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);

                foreach (var field in fieldValues)
                {
                    command.Parameters.AddWithValue($"@{field.Key}", field.Value ?? DBNull.Value);
                }

                try
                {
                    connection.Open();
                    r.TotalRow = command.ExecuteNonQuery();
                    r.IsSuccess = true;
                }
                catch (Exception ex)
                {
                    r.IsSuccess = false;
                    r.ErrorText = ex.ToString();
                }
            }
            return r;
        }

        /// <summary>
        /// Cập nhật một số trường theo ID
        /// </summary>
        /// <typeparam name="T">Model</typeparam>
        /// <param name="fieldValues"></param>
        /// <param name="ID"></param>
        /// <returns></returns>
        public static ResultQuery UpdateFieldsByID<T>(Dictionary<object, object> fieldValues, long ID)
        {
            ResultQuery r = new ResultQuery();
            r.TotalRow = 1;
            Type type = typeof(T);
            string tableName = type.Name;
            tableName = tableName.EndsWith("Model") ? tableName.Replace("Model", "") : tableName;

            string setClause = string.Join(", ", fieldValues.Keys.Select(key => $"{key} = @{key}"));

            string query = $"UPDATE {tableName} SET {setClause} WHERE ID = {ID}";

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);

                foreach (var field in fieldValues)
                {
                    command.Parameters.AddWithValue($"@{field.Key}", field.Value ?? DBNull.Value);
                }

                try
                {
                    connection.Open();
                    r.TotalRow = command.ExecuteNonQuery();
                    r.IsSuccess = true;
                }
                catch (Exception ex)
                {
                    r.IsSuccess = false;
                    r.ErrorText = ex.ToString();
                }
            }
            return r;
        }

        /// <summary>
        /// Cập nhật trường theo GUID ID
        /// </summary>
        public static ResultQuery UpdateFieldsByGuidID<T>(Dictionary<object, object> fieldValues, Guid ID)
        {
            ResultQuery r = new ResultQuery();
            r.TotalRow = 1;
            Type type = typeof(T);
            string tableName = type.Name;
            tableName = tableName.EndsWith("Model") ? tableName.Replace("Model", "") : tableName;

            string setClause = string.Join(", ", fieldValues.Keys.Select(key => $"{key} = @{key}"));

            string query = $"UPDATE {tableName} SET {setClause} WHERE ID = '{ID}'";

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);

                foreach (var field in fieldValues)
                {
                    command.Parameters.AddWithValue($"@{field.Key}", field.Value ?? DBNull.Value);
                }

                try
                {
                    connection.Open();
                    r.TotalRow = command.ExecuteNonQuery();
                    r.IsSuccess = true;
                }
                catch (Exception ex)
                {
                    r.IsSuccess = false;
                    r.ErrorText = ex.ToString();
                }
            }
            return r;
        }

        public static ResultQuery UpdateBatch<T>(List<T> models, int batchSize = 500)
        {
            ResultQuery r = new ResultQuery();
            r.TotalRow = models?.Count ?? 0;
            if (models == null || models.Count == 0)
                return r;

            r.IsSuccess = true;
            int totalUpdate = 0;

            for (int i = 0; i < models.Count; i += batchSize)
            {
                var batch = models.Skip(i).Take(batchSize).ToList();
                var result = Update(batch); // Gọi hàm Insert<T> đã tối ưu trước đó

                if (!result.IsSuccess)
                {
                    // Nếu 1 batch lỗi thì dừng lại, rollback batch đó, trả về lỗi luôn
                    r.IsSuccess = false;
                    r.ErrorText = $"Batch {i / batchSize + 1}: " + result.ErrorText;
                    r.TotalRow = totalUpdate;
                    return r;
                }
                totalUpdate += batch.Count;
            }

            r.TotalRow = totalUpdate;
            return r;
        }

        public static ResultQuery Update<T>(List<T> models)
        {
            ResultQuery r = new ResultQuery();
            if (models == null || models.Count == 0) return r;
            r.TotalRow = models.Count;

            Type type = typeof(T);
            PropertyInfo[] props = type.GetProperties();
            string tableName = type.Name;
            tableName = tableName.EndsWith("Model") ? tableName.Replace("Model", "") : tableName;

            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        foreach (var model in models)
                        {
                            string sql = SQLUpdate(model);
                            using (SqlCommand cmd = conn.CreateCommand())
                            {
                                cmd.CommandTimeout = Timeout;
                                cmd.CommandType = CommandType.Text;
                                cmd.CommandText = sql;
                                cmd.Transaction = tran;

                                foreach (var prop in props)
                                {
                                    object value = prop.GetValue(model, null);
                                    SqlDbType dbType = ConvertToSQLType(prop.PropertyType);
                                    string paramName = "@" + prop.Name;

                                    if (value != null)
                                    {
                                        if (prop.PropertyType.Equals(typeof(DateTime)) || prop.PropertyType.Equals(typeof(DateTime?)))
                                        {
                                            if ((DateTime)value == DateTime.MinValue)
                                                value = _minDate;
                                            else
                                            {
                                                if (prop.Name == sConfig.UpdatedDate)
                                                {
                                                    cmd.Parameters.Add(paramName, dbType).Value = DateTime.Now;
                                                }
                                                else
                                                    cmd.Parameters.Add(paramName, dbType).Value = value;
                                            }
                                        }
                                        else
                                        {
                                            if (prop.Name == sConfig.UpdatedBy)
                                            {
                                                cmd.Parameters.Add(paramName, dbType).Value = "";
                                            }
                                            else
                                                cmd.Parameters.Add(paramName, dbType).Value = value;
                                        }
                                    }
                                    else
                                    {
                                        if (prop.PropertyType.Equals(typeof(DateTime?)))
                                        {
                                            if (prop.Name == sConfig.UpdatedDate)
                                            {
                                                cmd.Parameters.Add(paramName, dbType).Value = DateTime.Now;
                                            }
                                            else
                                                cmd.Parameters.Add(paramName, dbType).Value = DBNull.Value;
                                        }
                                        else
                                        {
                                            if (prop.Name == sConfig.UpdatedBy)
                                            {
                                                cmd.Parameters.Add(paramName, dbType).Value = "";
                                            }
                                            else
                                                cmd.Parameters.Add(paramName, dbType).Value = "";
                                        }
                                    }
                                }

                                cmd.ExecuteNonQuery();
                            }
                        }

                        r.IsSuccess = true;
                        tran.Commit();
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        r.IsSuccess = false;
                        r.ErrorText = ex.Message;
                    }
                    finally
                    {
                        if (conn.State != ConnectionState.Closed) conn.Close();
                        conn.Dispose();
                    }
                    return r;
                }
            }
        }
        #endregion

        #region DELETE

        /// <summary>
        /// Xóa theo GUID ID
        /// </summary>
        public static ResultQuery DeleteByGuidID<T>(Guid id) where T : new()
        {
            T model = new T();
            Type type = model.GetType();
            ResultQuery r = new ResultQuery();
            r.TotalRow = 0;
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                try
                {
                    string sql = SQLDelete(type.Name, id);
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandTimeout = Timeout;
                    cmd.Connection.Open();
                    r.TotalRow = cmd.ExecuteNonQuery();
                    r.IsSuccess = true;
                }
                catch (Exception ex)
                {
                    r.IsSuccess = false;
                    r.ErrorText = ex.ToString();
                }
                finally
                {
                    if (conn.State != ConnectionState.Closed) conn.Close();
                    conn.Dispose();
                }
            }
            return r;
        }

        /// <summary>
        /// Xóa theo ID
        /// </summary>
        public static ResultQuery DeleteByID<T>(Int64 id) where T : new()
        {
            ResultQuery r = new ResultQuery();
            r.TotalRow = 0;
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                T model = new T();
                string tableName = model.GetType().Name;
                tableName = tableName.EndsWith("Model") ? tableName.Replace("Model", "") : tableName;
                try
                {
                    string sql = string.Format("DELETE FROM {0} WHERE ID = {1}", tableName, id);
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.CommandTimeout = Timeout;
                    cmd.CommandType = CommandType.Text;
                    conn.Open();
                    r.TotalRow = cmd.ExecuteNonQuery();
                    r.IsSuccess = true;
                }
                catch (Exception ex)
                {
                    r.IsSuccess = false;
                    r.ErrorText = ex.ToString();
                }
                finally
                {
                    if (conn.State != ConnectionState.Closed) conn.Close();
                    conn.Dispose();
                }
            }
            return r;
        }

        /// <summary>
        /// Xóa theo biểu thức
        /// </summary>
        public static ResultQuery DeleteByExpression<T>(Expression exp) where T : new()
        {
            T model = new T();
            Type type = model.GetType();
            ResultQuery r = new ResultQuery();
            r.TotalRow = 0;
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                try
                {
                    string sql = SQLDelete(type.Name, exp);
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandTimeout = Timeout;
                    cmd.Connection.Open();

                    r.TotalRow = cmd.ExecuteNonQuery();
                    r.IsSuccess = true;
                }
                catch (Exception ex)
                {
                    r.IsSuccess = false;
                    r.ErrorText = ex.ToString();
                }
                finally
                {
                    if (conn.State != ConnectionState.Closed) conn.Close();
                    conn.Dispose();
                }
            }
            return r;
        }

        /// <summary>
        /// Xóa theo danh sách ID
        /// </summary>
        public static ResultQuery DeleteByListID<T>(List<int> listID) where T : new()
        {
            ResultQuery r = new ResultQuery();
            r.TotalRow = 0;
            T model = new T();
            Type type = model.GetType();
            string tableName = type.Name;
            tableName = tableName.EndsWith("Model") ? tableName.Replace("Model", "") : tableName;

            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                try
                {
                    string sql = "DELETE FROM " + tableName + " WHERE ID IN (" + string.Join(", ", listID) + ")";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandTimeout = Timeout;
                    cmd.Connection.Open();

                    r.TotalRow = cmd.ExecuteNonQuery();
                    r.IsSuccess = true;
                }
                catch (Exception ex)
                {
                    r.IsSuccess = false;
                    r.ErrorText = ex.ToString();
                }
                finally
                {
                    if (conn.State != ConnectionState.Closed) conn.Close();
                    conn.Dispose();
                }
            }
            return r;
        }

        /// <summary>
        /// Xóa theo danh sách GUID
        /// </summary>
        public static ResultQuery DeleteByListGuidID<T>(List<string> listID) where T : new()
        {
            ResultQuery r = new ResultQuery();
            r.TotalRow = 0;
            T model = new T();
            Type type = model.GetType();
            string tableName = type.Name;
            tableName = tableName.EndsWith("Model") ? tableName.Replace("Model", "") : tableName;

            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                try
                {
                    string sql = "DELETE FROM " + tableName + " WHERE ID IN (" + string.Join(", ", listID) + ")";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandTimeout = Timeout;
                    cmd.Connection.Open();

                    r.TotalRow = cmd.ExecuteNonQuery();
                    r.IsSuccess = true;
                }
                catch (Exception ex)
                {
                    r.IsSuccess = false;
                    r.ErrorText = ex.ToString();
                }
                finally
                {
                    if (conn.State != ConnectionState.Closed) conn.Close();
                    conn.Dispose();
                }
            }
            return r;
        }
        #endregion

        #region STRING QUERY
        static string SQLSelect(string tableName, Expression exp)
        {
            tableName = tableName.EndsWith("Model") ? tableName.Replace("Model", "") : tableName;

            string sql = "SELECT * FROM " + tableName;
            if (exp != null)
                sql += " WHERE " + exp.ToString();
            return sql;
        }
        static string SQLInsert<T>(T model)
        {
            Type type = model.GetType();
            string tableName = type.Name;
            tableName = tableName.EndsWith("Model") ? tableName.Replace("Model", "") : tableName;

            string Insert = "INSERT INTO [" + tableName + "] (";
            PropertyInfo[] pis = type.GetProperties();

            for (int i = 0; i < pis.Length; i++)
            {
                if (!pis[i].Name.Equals("ID"))
                {
                    Insert = Insert + pis[i].Name;
                    Insert = Insert + ",";
                }
            }
            Insert = Insert.Substring(0, Insert.Length - 1);
            Insert = Insert + ") VALUES (";
            for (int i = 0; i < pis.Length; i++)
            {
                if (!pis[i].Name.Equals("ID"))
                {
                    Insert = Insert + "@";
                    Insert = Insert + pis[i].Name;
                    Insert = Insert + ",";
                }
            }
            Insert = Insert.Substring(0, Insert.Length - 1);
            Insert = Insert + "); SELECT SCOPE_IDENTITY()";
            return Insert;
        }
        static string SQLInsert_GuidID<T>(T model)
        {
            Type type = model.GetType();
            string tableName = type.Name;
            tableName = tableName.EndsWith("Model") ? tableName.Replace("Model", "") : tableName;

            string Insert = "INSERT INTO [" + tableName + "] (";
            PropertyInfo[] pis = type.GetProperties();

            for (int i = 0; i < pis.Length; i++)
            {
                Insert = Insert + pis[i].Name;
                Insert = Insert + ",";
            }
            Insert = Insert.Substring(0, Insert.Length - 1);
            Insert = Insert + ") VALUES (";
            for (int i = 0; i < pis.Length; i++)
            {
                Insert = Insert + "@";
                Insert = Insert + pis[i].Name;
                Insert = Insert + ",";
            }
            Insert = Insert.Substring(0, Insert.Length - 1);
            Insert = Insert + "); SELECT SCOPE_IDENTITY()";
            return Insert;
        }
        static string SQLUpdate<T>(T model)
        {
            Type type = model.GetType();
            string tableName = type.Name;
            tableName = tableName.EndsWith("Model") ? tableName.Replace("Model", "") : tableName;

            string Update = "UPDATE [" + tableName + "] SET ";
            PropertyInfo[] pis = type.GetProperties();

            for (int i = 0; i < pis.Length; i++)
            {
                if (!pis[i].Name.Equals("ID"))
                {
                    Update = Update + pis[i].Name;
                    Update = Update + "=@" + pis[i].Name;
                    Update = Update + ",";
                }
            }
            Update = Update.Substring(0, Update.Length - 1);
            Update = Update + " WHERE ID=" + type.GetProperty("ID").GetValue(model, null).ToString();

            return Update;
        }
        static string SQLUpdate_GuidID<T>(T model)
        {
            Type type = model.GetType();
            string tableName = type.Name;
            tableName = tableName.EndsWith("Model") ? tableName.Replace("Model", "") : tableName;

            string Update = "UPDATE [" + tableName + "] SET ";
            PropertyInfo[] pis = type.GetProperties();

            for (int i = 0; i < pis.Length; i++)
            {
                if (!pis[i].Name.Equals("ID"))
                {
                    Update = Update + pis[i].Name;
                    Update = Update + "=@" + pis[i].Name;
                    Update = Update + ",";
                }
            }
            Update = Update.Substring(0, Update.Length - 1);
            Update = Update + $" WHERE ID= '{type.GetProperty("ID").GetValue(model, null).ToString()}'";

            return Update;
        }
        static string SQLDelete<T>(T model)
        {
            Type type = model.GetType();
            string tableName = type.Name;
            tableName = tableName.EndsWith("Model") ? tableName.Replace("Model", "") : tableName;

            PropertyInfo pi = type.GetProperty("ID");
            string Delete = "DELETE FROM [" + tableName + "] WHERE ID = " + pi.GetValue(model);
            return Delete;
        }
        static string SQLDelete(string tableName, Guid id)
        {
            tableName = tableName.EndsWith("Model") ? tableName.Replace("Model", "") : tableName;

            string Delete = "DELETE FROM [" + tableName + $"] WHERE ID = '{id.ToString()}'";
            return Delete;
        }
        static string SQLDelete(string tableName, Expression exp)
        {
            tableName = tableName.EndsWith("Model") ? tableName.Replace("Model", "") : tableName;

            string Delete = $"DELETE FROM [{tableName}] WHERE {exp.ToString()}";
            return Delete;
        }
        #endregion
        static SqlDbType ConvertToSQLType(Type type)
        {
            if (type == typeof(string))
            {
                return SqlDbType.NVarChar;
            }
            if (type == typeof(int))
            {
                return SqlDbType.Int;
            }
            if (type == typeof(Int16))
            {
                return SqlDbType.SmallInt;
            }
            if (type == typeof(Int64) || type == typeof(long))
            {
                return SqlDbType.BigInt;
            }
            if (type == typeof(DateTime) || type == typeof(DateTime?))
            {
                return SqlDbType.DateTime;
            }
            if (type == typeof(Decimal))
            {
                return SqlDbType.Decimal;
            }
            if (type == typeof(Double))
            {
                return SqlDbType.Float;
            }
            if (type == typeof(bool))
            {
                return SqlDbType.Bit;
            }
            return SqlDbType.NVarChar;
        }
        static bool IsNumberType(object value)
        {
            Type type = value.GetType();
            if (type == typeof(int) || type == typeof(float) || type == typeof(double) || type == typeof(decimal))
                return true;
            else
            {
                return false;
            }
        }
    }
}