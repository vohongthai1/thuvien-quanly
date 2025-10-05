using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace ThuVienDTU
{
    public class LopKetNoi
    {
        private string connectionString;

        public LopKetNoi()
        {
            try
            {
                // Thử lấy từ Web.config trước
                connectionString = ConfigurationManager.ConnectionStrings["ThuVienDTU"]?.ConnectionString;

                // Nếu không có trong Web.config, dùng connection string mặc định
                if (string.IsNullOrEmpty(connectionString))
                {
                    connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\CS_434_E\ThuVienDTU\ThuVienDTU\ThuVienDTU\App_Data\CSDL.mdf;Integrated Security=True";
                }
            }
            catch (Exception)
            {
                // Fallback connection string
                connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\CS_434_E\ThuVienDTU\ThuVienDTU\ThuVienDTU\App_Data\CSDL.mdf;Integrated Security=True";
            }
        }

        /// <summary>
        /// Constructor với connection string tùy chỉnh
        /// </summary>
        /// <param name="customConnectionString">Connection string tùy chỉnh</param>
        public LopKetNoi(string customConnectionString)
        {
            connectionString = customConnectionString;
        }

        /// <summary>
        /// Load dữ liệu từ database trả về DataTable
        /// </summary>
        /// <param name="sql">Câu lệnh SQL SELECT</param>
        /// <returns>DataTable chứa dữ liệu</returns>
        public DataTable LoadData(string sql)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi load dữ liệu: " + ex.Message);
            }
            return dt;
        }

        /// <summary>
        /// Load dữ liệu có tham số từ database
        /// </summary>
        /// <param name="sql">Câu lệnh SQL</param>
        /// <param name="parameters">Mảng tham số</param>
        /// <returns>DataTable chứa dữ liệu</returns>
        public DataTable LoadData(string sql, SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        if (parameters != null)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi load dữ liệu có tham số: " + ex.Message);
            }
            return dt;
        }

        /// <summary>
        /// Thực hiện câu lệnh INSERT, UPDATE, DELETE
        /// </summary>
        /// <param name="sql">Câu lệnh SQL</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int Nonquery(string sql)
        {
            int ketQua = 0;
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        ketQua = cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thực hiện câu lệnh: " + ex.Message);
            }
            return ketQua;
        }

        /// <summary>
        /// Thực hiện câu lệnh có tham số
        /// </summary>
        /// <param name="sql">Câu lệnh SQL</param>
        /// <param name="parameters">Mảng tham số</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int Nonquery(string sql, SqlParameter[] parameters)
        {
            int ketQua = 0;
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        if (parameters != null)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }
                        ketQua = cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thực hiện câu lệnh có tham số: " + ex.Message);
            }
            return ketQua;
        }

        /// <summary>
        /// Lấy giá trị đầu tiên của dòng đầu tiên
        /// </summary>
        /// <param name="sql">Câu lệnh SQL</param>
        /// <returns>Object giá trị</returns>
        public object Scalar(string sql)
        {
            object ketQua = null;
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        ketQua = cmd.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thực hiện Scalar: " + ex.Message);
            }
            return ketQua ?? 0; // Trả về 0 thay vì null
        }

        /// <summary>
        /// Lấy giá trị đầu tiên có tham số
        /// </summary>
        /// <param name="sql">Câu lệnh SQL</param>
        /// <param name="parameters">Mảng tham số</param>
        /// <returns>Object giá trị</returns>
        public object Scalar(string sql, SqlParameter[] parameters)
        {
            object ketQua = null;
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        if (parameters != null)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }
                        ketQua = cmd.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thực hiện Scalar có tham số: " + ex.Message);
            }
            return ketQua ?? 0; // Trả về 0 thay vì null
        }

        /// <summary>
        /// Kiểm tra kết nối database
        /// </summary>
        /// <returns>True nếu kết nối thành công</returns>
        public bool TestConnection()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Lấy connection string hiện tại
        /// </summary>
        /// <returns>Connection string</returns>
        public string GetConnectionString()
        {
            return connectionString;
        }
    }
}