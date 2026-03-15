using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QuanLyHosting.Data
{
    internal class ChiTietHoaDon
    {
        [Key] public int ID { get; set; }
        public int HoaDonID { get; set; }
        [ForeignKey("HoaDonID")]
        public virtual HoaDon HoaDon { get; set; }
        public int? GoiHostingID { get; set; }
        public virtual GoiHosting GoiHosting { get; set; }
        public int? TenMienID { get; set; }
        public virtual TenMien TenMien { get; set; }
        public int SoNam { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
    }
    [NotMapped]
    public class DanhSachHoaDon_ChiTiet
    {
        public int ID { get; set; }
        public int HoaDonID { get; set; }
        public int GoiHostingID { get; set; }
        public int SoNam { get; set; } // BỎ chữ private ở đây đi ní nhé
        public string TenGoi { get; set; }
        public int TenMienID { get; set; }
        public int SoLuong { get; set; } // Thống nhất tên SoLuong
        public decimal DonGia { get; set; } // Dùng decimal cho tiền
        public decimal ThanhTien => SoLuong * DonGia * (SoNam > 0 ? SoNam : 1);

    }
}
