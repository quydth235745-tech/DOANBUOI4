using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QuanLyHosting.Data
{
    internal class GiaHanTaiKhoan
    {
        [Key] public int ID { get; set; }
        public int KhachHangID { get; set; }
        [ForeignKey("KhachHangID")]
        public virtual KhachHang KhachHang { get; set; }
        public string DichVuGiaHan { get; set; } // Hosting hay Tên miền
        public DateTime NgayGiaHan { get; set; }
        public DateTime NgayHetHanMoi { get; set; }
        public decimal SoTien { get; set; }
    }
}
