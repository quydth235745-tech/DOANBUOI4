using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QuanLyHosting.Data
{
    internal class GoiHosting
    {
        [Key] public int ID { get; set; }
        [Required] public string TenGoi { get; set; }
        public decimal DonGia { get; set; }
        public int DungLuong { get; set; }
        public int BangThong { get; set; }
        public string HinhAnh { get; set; } // Nút "Đổi ảnh" trang 11
        public string MoTa { get; set; }
        public int LoaiHostingID { get; set; }
        [ForeignKey("LoaiHostingID")]
        public virtual LoaiHosting LoaiHosting { get; set; }
        public int NhaCungCapID { get; set; }
        [ForeignKey("NhaCungCapID")]
        public virtual NhaCungCap NhaCungCap { get; set; }

        public virtual ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; }
    }
    [NotMapped]
    public class DanhSachSanPham
    {
        public int ID { get; set; }
        public int NhaCungCapID { get; set; }
        public string TenNhaCungCap { get; set; } // Thêm
        public int LoaiSanPhamID { get; set; }
        public string TenLoai { get; set; } // Thêm
        public string TenGoi { get; set; }
        public int DonGia { get; set; }
        public int DungLuong { get; set; }
        public int BangThong { get; set; }
        public string? HinhAnh { get; set; }
        public string? MoTa { get; set; }

    }
}
