using QuanLyHosting.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QuanLyHosting
{
    public partial class frmHoaDon : Form
    {
        public frmHoaDon()
        {
            InitializeComponent();
        }
        QLHTDbContext context = new QLHTDbContext(); // Khởi tạo biến ngữ cảnh CSDL
        int id;

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            LoadDataGridView();
        }
        private void LoadDataGridView()
        {
            // Lấy danh sách hóa đơn kèm tên Nhân viên và Khách hàng
            var ds = context.HoaDon.Select(r => new DanhSachHoaDon
            {
                ID = r.ID,
                HoVaTenNhanVien = r.NhanVien.HoVaTen, // Tùy tên cột trong bảng NhanVien
                HoVaTenKhachHang = r.KhachHang.HoVaTen,
                NgayLap = r.NgayLap,
                TongTienHoaDon = (double?)r.TongTien,
                XemChiTiet = "Xem chi tiết"
            }).ToList();

            dataGridView.DataSource = ds;
        }

        private void btnLapHoaDon_Click(object sender, EventArgs e)
        {
            using (frmHoaDon_ChiTiet chiTiet = new frmHoaDon_ChiTiet())
            {
                chiTiet.ShowDialog();
                LoadDataGridView(); // <-- PHẢI CÓ DÒNG NÀY để cập nhật danh sách
            }
        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            using (frmHoaDon_ChiTiet chiTiet = new frmHoaDon_ChiTiet(id))
            {
                chiTiet.ShowDialog();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {


        }

        private void btnThoat_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {

        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {

        }

        private void btnNhap_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Lấy ID từ cột "ID" của dòng đang chọn
                id = Convert.ToInt32(dataGridView.Rows[e.RowIndex].Cells["ID"].Value);
            }
        }
    }
}
