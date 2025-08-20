using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyPhanPhoi
{
    public partial class GUI : Form
    {
        private DatabaseManager dbManager;

        public GUI()
        {
            InitializeComponent();
            dbManager = new DatabaseManager();
        }

        private void GUI_Load(object sender, EventArgs e)
        {
            // Load data for all DataGridViews
            LoadNhaCungCapData();
            LoadSanPhamData();
            LoadDonDatHangData();
            LoadNhaCungCapCoSDTView();
        }

        #region Load Data Methods
        private void LoadNhaCungCapData()
        {
            dgvNhaCungCap.DataSource = dbManager.GetAllNhaCungCap();
        }

        private void LoadSanPhamData()
        {
            dgvSanPham.DataSource = dbManager.GetAllSanPham();
        }

        private void LoadDonDatHangData()
        {
            dgvDonDatHang.DataSource = dbManager.GetAllDonDatHang();
        }

        private void LoadNhaCungCapCoSDTView()
        {
            dgvNhaCungCapCoSDT.DataSource = dbManager.GetNhaCungCapCoSDTView();
        }
        #endregion

        #region Button Click Events
        private void btnTimKiemNCC_Click(object sender, EventArgs e)
        {
            string tenNCC = txtTimKiemNCC.Text.Trim();
            if (string.IsNullOrEmpty(tenNCC))
            {
                MessageBox.Show("Vui lòng nhập tên nhà cung cấp cần tìm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dgvKetQuaTimKiem.DataSource = dbManager.TimKiemNhaCungCapTheoTen(tenNCC);
        }

        private void btnCapNhatDonGia_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtMaSP.Text, out int maSP))
                {
                    MessageBox.Show("Mã sản phẩm không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!decimal.TryParse(txtDonGiaMoi.Text, out decimal donGiaMoi))
                {
                    MessageBox.Show("Đơn giá mới không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int rowsAffected = dbManager.CapNhatDonGiaSanPham(maSP, donGiaMoi);
                MessageBox.Show($"Đã cập nhật mã sản phẩm {rowsAffected}!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Xóa dữ liệu nhập sau khi cập nhật
                txtMaSP.Clear();
                txtDonGiaMoi.Clear();

                // Refresh data
                LoadDonDatHangData();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi SQL: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnThemDonDatHang_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtDDH_MaSP.Text, out int maSP) ||
                    string.IsNullOrEmpty(txtDDH_TenSP.Text) ||
                    !int.TryParse(txtDDH_SoLuong.Text, out int soLuong) ||
                    !decimal.TryParse(txtDDH_DonGia.Text, out decimal donGia) ||
                    !int.TryParse(txtDDH_MaNCC.Text, out int maNCC))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Thêm đơn đặt hàng
                DataTable result = dbManager.ThemDonDatHang(maSP, txtDDH_TenSP.Text, soLuong, donGia, maNCC);

                if (result != null && result.Rows.Count > 0)
                {
                    decimal tongTien = soLuong * donGia;

                    Console.WriteLine($"SoLuong: {soLuong}, DonGia: {donGia}, TongTien: {tongTien}");

                    MessageBox.Show($"Đã thêm đơn đặt hàng thành công! Tổng tiền: {tongTien:N0} VNĐ",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Xóa dữ liệu nhập sau khi thêm thành công
                    txtDDH_MaSP.Clear();
                    txtDDH_TenSP.Clear();
                    txtDDH_SoLuong.Clear();
                    txtDDH_DonGia.Clear();
                    txtDDH_MaNCC.Clear();

                    // Cập nhật danh sách đơn đặt hàng
                    LoadDonDatHangData();
                }
            }
            catch (SqlException ex)
            {
                // Kiểm tra thông báo lỗi cụ thể từ trigger
                if (ex.Message.Contains("Không thể đặt hàng sản phẩm chưa có trong danh sách"))
                {
                    MessageBox.Show("Không thể đặt hàng sản phẩm chưa có trong danh sách! Vui lòng kiểm tra lại mã sản phẩm.",
                        "Lỗi kiểm tra dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show($"Lỗi SQL: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        private void btnThemNCC_Click(object sender, EventArgs e)
        {
            try
            {
                string tenNCC = txtNCC_Ten.Text.Trim();
                string maGiaoDich = txtNCC_MaGD.Text.Trim();
                string dienThoai = txtNCC_DienThoai.Text.Trim();

                // Validate required fields
                if (string.IsNullOrEmpty(tenNCC))
                {
                    MessageBox.Show("Vui lòng nhập tên nhà cung cấp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Validate phone number format if provided
                if (!string.IsNullOrEmpty(dienThoai))
                {
                    // Check if phone number is exactly 10 digits
                    if (dienThoai.Length != 10 || !dienThoai.All(char.IsDigit))
                    {
                        MessageBox.Show("Số điện thoại phải có đúng 10 chữ số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                // Attempt to add the supplier
                dbManager.ThemNhaCungCap(tenNCC, maGiaoDich, dienThoai);
                MessageBox.Show("Đã thêm nhà cung cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Clear input fields after successful addition
                txtNCC_Ten.Clear();
                txtNCC_MaGD.Clear();
                txtNCC_DienThoai.Clear();

                // Refresh data
                LoadNhaCungCapData();
                LoadNhaCungCapCoSDTView();
            }
            catch (SqlException ex)
            {
                // Handle specific SQL exceptions
                if (ex.Message.Contains("UNIQUE KEY constraint") || ex.Message.Contains("UNIQUE constraint"))
                {
                    MessageBox.Show("Số điện thoại này đã được sử dụng bởi một nhà cung cấp khác!",
                        "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (ex.Message.Contains("CHECK constraint"))
                {
                    MessageBox.Show("Số điện thoại không đúng định dạng. Vui lòng nhập đúng 10 chữ số!",
                        "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show($"Lỗi SQL: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnThemSanPham_Click(object sender, EventArgs e)
        {
            try
            {
                string tenSP = txtSP_Ten.Text.Trim();

                if (!int.TryParse(txtSP_MaNCC.Text, out int maNCC))
                {
                    MessageBox.Show("Mã nhà cung cấp không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (string.IsNullOrEmpty(tenSP))
                {
                    MessageBox.Show("Vui lòng nhập tên sản phẩm!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                dbManager.ThemSanPham(tenSP, maNCC);
                MessageBox.Show("Đã thêm sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refresh data
                LoadSanPhamData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion
    }
}
