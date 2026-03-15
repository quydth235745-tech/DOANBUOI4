using QuanLyHosting.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Linq;

namespace QuanLyHosting
{
    public partial class frmGoiHosting : Form
    {
        public frmGoiHosting()
        {
            InitializeComponent();
        }
        QLHTDbContext context = new QLHTDbContext(); // Khởi tạo biến ngữ cảnh CSDL
        bool xuLyThem = false; // Kiểm tra có nhấn vào nút Thêm hay không?
        int id; // Lấy mã sản phẩm (dùng cho Sửa và Xóa)
        string imagesFolder = Application.StartupPath.Replace("bin\\Debug\\net5.0-windows", "Images");
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            txtTenGoi.Enabled = giaTri;
            numDungLuong.Enabled = giaTri;
            numDonGia.Enabled = giaTri;
            txtBangThong.Enabled = giaTri;
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }
        public void LayLoaiHostingVaoComboBox()
        {
            cboLoaiHosting.DataSource = context.LoaiHosting.ToList();
            cboLoaiHosting.ValueMember = "ID";
            cboLoaiHosting.DisplayMember = "TenLoai";
        }
        public void LayNhaCungCapVaoComboBox()
        {
            var ds = context.NhaCungCap.ToList();

            cboNhaCungCap.ValueMember = "ID";          // 1. Đặt cái này trước
            cboNhaCungCap.DisplayMember = "TenNhaCungCap"; // 2. Đặt cái này nhì
            cboNhaCungCap.DataSource = ds;            // 3. Gán dữ liệu sau
        }


        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmGoiHosting_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            // 1. Gọi đúng tên hàm ní đã viết ở trên
            LayLoaiHostingVaoComboBox();
            LayNhaCungCapVaoComboBox();

            dataGridView.AutoGenerateColumns = false;

            // 2. Sửa lại đoạn Select cho đúng với class GoiHosting
            var sp = context.GoiHosting.Select(r => new DanhSachSanPham
            {
                ID = r.ID,
                LoaiSanPhamID = r.LoaiHostingID,
                TenLoai = r.LoaiHosting.TenLoai, // Dùng đúng tên TenLoai
                NhaCungCapID = r.NhaCungCapID,
                TenNhaCungCap = r.NhaCungCap.TenNhaCungCap,
                TenGoi = r.TenGoi,
                DungLuong = r.DungLuong,
                BangThong = r.BangThong, // Đảm bảo trong GoiHosting.cs đã có property này
                DonGia = (int)r.DonGia,
                HinhAnh = r.HinhAnh
            }).ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = sp;

            // 3. Binding chuẩn theo tên thuộc tính mới
            cboLoaiHosting.DataBindings.Clear();
            cboLoaiHosting.DataBindings.Add("SelectedValue", bindingSource, "LoaiSanPhamID", false, DataSourceUpdateMode.Never);

            cboNhaCungCap.DataBindings.Clear();
            cboNhaCungCap.DataBindings.Add("SelectedValue", bindingSource, "NhaCungCapID", false, DataSourceUpdateMode.Never);

            txtTenGoi.DataBindings.Clear();
            txtTenGoi.DataBindings.Add("Text", bindingSource, "TenGoi", false, DataSourceUpdateMode.Never);

            txtMoTa.DataBindings.Clear();
            txtMoTa.DataBindings.Add("Text", bindingSource, "MoTa", false, DataSourceUpdateMode.Never);

            numDungLuong.DataBindings.Clear();
            numDungLuong.DataBindings.Add("Value", bindingSource, "DungLuong", false, DataSourceUpdateMode.Never);

            numDonGia.DataBindings.Clear();
            numDonGia.DataBindings.Add("Value", bindingSource, "DonGia", false, DataSourceUpdateMode.Never);

            txtBangThong.DataBindings.Clear();
            txtBangThong.DataBindings.Add("Text", bindingSource, "BangThong", false, DataSourceUpdateMode.Never);

            picHinhAnh.DataBindings.Clear();
            Binding hinhAnh = new Binding("ImageLocation", bindingSource, "HinhAnh");
            hinhAnh.Format += (s, e) =>
            {
                e.Value = Path.Combine(imagesFolder, e.Value.ToString());
            };
            picHinhAnh.DataBindings.Add(hinhAnh);

            dataGridView.DataSource = bindingSource;
        }


        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnThem_Click_1(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            txtTenGoi.Clear();
            txtMoTa.Clear();
            txtBangThong.Clear();
            // Reset giá trị về mức thấp nhất
            numDungLuong.Value = numDungLuong.Minimum;
            numDonGia.Value = numDonGia.Minimum;

            txtTenGoi.Focus();
        }

        private void btnSua_Click_1(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            txtTenGoi.Clear();
            txtMoTa.Clear();
            txtBangThong.Clear();

            // Reset giá trị về mức thấp nhất
            numDungLuong.Value = numDungLuong.Minimum;
            numDonGia.Value = numDonGia.Minimum;

            txtTenGoi.Focus();
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null) return;

            if (MessageBox.Show("Xác nhận xóa gói này?", "Xóa", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["colIDHosting"].Value);
                var h = context.GoiHosting.Find(id);
                if (h != null)
                {
                    context.GoiHosting.Remove(h);
                    context.SaveChanges();
                    frmGoiHosting_Load(sender, e); // Tải lại dữ liệu mới nhất
                }
            }
        }

        private void btnLuu_Click_1(object sender, EventArgs e)
        {
            // 1. Kiểm tra ComboBox có bị trống không trước khi lấy giá trị
            if (cboLoaiHosting.SelectedValue == null || cboNhaCungCap.SelectedValue == null)
            {
                MessageBox.Show("Ní chưa chọn Loại Hosting hoặc Nhà cung cấp kìa!");
                return; // Dừng lại luôn, không chạy code bên dưới nữa nên sẽ không bị NullReference
            }

            try
            {
                if (xuLyThem)
                {
                    GoiHosting h = new GoiHosting
                    {
                        TenGoi = txtTenGoi.Text,
                        BangThong = int.TryParse(txtBangThong.Text, out int bangThong) ? bangThong : 0, // Chuyển đổi BangThong từ TextBox
                        DungLuong = (int)numDungLuong.Value,
                        DonGia = numDonGia.Value,
                        LoaiHostingID = (int)cboLoaiHosting.SelectedValue,
                        NhaCungCapID = (int)cboNhaCungCap.SelectedValue,
                        HinhAnh = "",
                        MoTa = ""
                    };
                    context.GoiHosting.Add(h);
                }
                else // Trường hợp SỬA
                {
                    var h = context.GoiHosting.Find(id);
                    if (h != null)
                    {
                        h.TenGoi = txtTenGoi.Text;
                        h.MoTa = txtMoTa.Text;
                        h.BangThong = int.TryParse(txtBangThong.Text, out int bangThong) ? bangThong : 0; // Chuyển đổi BangThong từ TextBox
                        h.DungLuong = (int)numDungLuong.Value;
                        h.DonGia = numDonGia.Value;
                        h.HinhAnh = ""; // Cái này chưa có chức năng đổi ảnh nên cứ để trống tạm
                        h.MoTa = "";
                        // Cập nhật luôn cả 2 cái ID này khi sửa
                        h.LoaiHostingID = (int)cboLoaiHosting.SelectedValue;
                        h.NhaCungCapID = (int)cboNhaCungCap.SelectedValue;
                    }
                }

                // 3. Chốt hạ lưu xuống SQL
                context.SaveChanges();
                MessageBox.Show("Lưu thành công rồi nhé ní!");

                frmGoiHosting_Load(sender, e); // Nạp lại lưới dữ liệu
                BatTatChucNang(false); // Khóa các ô nhập lại
            }
            catch (Exception ex)
            {
                // Nếu vẫn lỗi, nó sẽ hiện thông báo này để ní biết tại sao
                MessageBox.Show("Lỗi CSDL: " + ex.InnerException?.Message ?? ex.Message);
            }
        }

        private void btnHuyBo_Click_1(object sender, EventArgs e)
        {
            frmGoiHosting_Load(sender, e); // Thoát trạng thái nhập liệu, nạp lại dữ liệu gốc
        }

        private void btnThoat_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDoiAnh_Click(object sender, EventArgs e)
        {

        }

        private void btnXoay_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView.Columns[e.ColumnIndex].Name == "HinhAnh" && e.Value != null)
            {
                string fileName = e.Value.ToString();
                string fullPath = Path.Combine(imagesFolder, fileName);

                // Kiểm tra file có tồn tại thật không trước khi nạp
                if (File.Exists(fullPath))
                {
                    using (Image tempImage = Image.FromFile(fullPath))
                    {
                        e.Value = new Bitmap(tempImage, 24, 24);
                    }
                }
                else
                {
                    // Nếu không thấy file, có thể gán một ảnh mặc định hoặc để trống
                    e.Value = null;
                }
                e.FormattingApplied = true;
            }
        }

        private void dataGridView_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }
    }
}
