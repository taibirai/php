using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace QuanLyPhanPhoi
{
    public class DatabaseManager
    {
        private string connectionString = @"Data Source=HoangTung\SQLEXPRESS01;Initial Catalog=QuanLyPhanPhoi;Integrated Security=True;Encrypt=False";

        // Get all suppliers
        public DataTable GetAllNhaCungCap()
        {
            return ExecuteQuery("SELECT * FROM Nhacungcap");
        }

        // Get all products
        public DataTable GetAllSanPham()
        {
            return ExecuteQuery("SELECT * FROM Sanpham");
        }

        // Get all orders
        public DataTable GetAllDonDatHang()
        {
            return ExecuteQuery("SELECT * FROM Dondathang");
        }

        // Get suppliers with phone numbers (using view)
        public DataTable GetNhaCungCapCoSDTView()
        {
            return ExecuteQuery("SELECT * FROM vw_NhaCungCapCoSDT");
        }

        // Search suppliers by name (using procedure)
        public DataTable TimKiemNhaCungCapTheoTen(string tenNCC)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand("proc_TimKiemNhaCungCapTheoTen", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@TenNCC", tenNCC);

                    DataTable dataTable = new DataTable();
                    connection.Open();
                    dataTable.Load(command.ExecuteReader());
                    return dataTable;
                }
            }
        }

        // Update product price (using procedure)
        public int CapNhatDonGiaSanPham(int maSP, decimal donGiaMoi)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand("proc_CapNhatDonGiaSanPham", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@MaSP", maSP);
                        command.Parameters.AddWithValue("@DonGiaMoi", donGiaMoi);

                        connection.Open();

                        // Sử dụng ExecuteScalar thay vì ExecuteReader để lấy giá trị đơn
                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            return Convert.ToInt32(result);
                        }
                        return 0;
                    }
                }
            }
            catch (Exception ex)
            {
                // Log lỗi nếu cần
                Console.WriteLine($"Error in CapNhatDonGiaSanPham: {ex.Message}");
                throw; // Ném lại ngoại lệ để xử lý ở lớp gọi
            }
        }





        // Add new order (will trigger validation and total calculation)
        public DataTable ThemDonDatHang(int maSP, string tenSP, int soLuong, decimal donGia, int maNCC)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Thêm đơn đặt hàng
                using (SqlCommand insertCommand = new SqlCommand())
                {
                    insertCommand.Connection = connection;
                    insertCommand.CommandText = "INSERT INTO Dondathang (MaSP, TenSP, Soluong, Dongia, MaNCC) VALUES (@MaSP, @TenSP, @SoLuong, @DonGia, @MaNCC)";
                    insertCommand.Parameters.AddWithValue("@MaSP", maSP);
                    insertCommand.Parameters.AddWithValue("@TenSP", tenSP);
                    insertCommand.Parameters.AddWithValue("@SoLuong", soLuong);
                    insertCommand.Parameters.AddWithValue("@DonGia", donGia);
                    insertCommand.Parameters.AddWithValue("@MaNCC", maNCC);

                    insertCommand.ExecuteNonQuery();
                }

                // Lấy kết quả từ trigger (bao gồm TongTien)
                using (SqlCommand selectCommand = new SqlCommand())
                {
                    selectCommand.Connection = connection;
                    selectCommand.CommandText = "SELECT TOP 1 d.*, (d.Dongia * d.Soluong) AS TongTien FROM Dondathang d WHERE d.MaSP = @MaSP ORDER BY d.MaSP DESC";
                    selectCommand.Parameters.AddWithValue("@MaSP", maSP);

                    DataTable result = new DataTable();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(selectCommand))
                    {
                        adapter.Fill(result);
                    }

                    return result;
                }
            }
        }


        // Add new supplier
        public void ThemNhaCungCap(string tenNCC, string maGiaoDich, string dienThoai)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = "INSERT INTO Nhacungcap (TenNCC, Magiaodich, Dienthoai) VALUES (@TenNCC, @MaGiaoDich, @DienThoai)";
                    command.Parameters.AddWithValue("@TenNCC", tenNCC);
                    command.Parameters.AddWithValue("@MaGiaoDich", string.IsNullOrEmpty(maGiaoDich) ? DBNull.Value : (object)maGiaoDich);
                    command.Parameters.AddWithValue("@DienThoai", string.IsNullOrEmpty(dienThoai) ? DBNull.Value : (object)dienThoai);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        // Add new product
        public void ThemSanPham(string tenSP, int maNCC)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = "INSERT INTO Sanpham (TenSP, MaNCC) VALUES (@TenSP, @MaNCC)";
                    command.Parameters.AddWithValue("@TenSP", tenSP);
                    command.Parameters.AddWithValue("@MaNCC", maNCC);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        // Helper method to execute queries
        private DataTable ExecuteQuery(string query)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    DataTable dataTable = new DataTable();
                    connection.Open();
                    dataTable.Load(command.ExecuteReader());
                    return dataTable;
                }
            }
        }
    }
}
