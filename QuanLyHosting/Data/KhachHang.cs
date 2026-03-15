using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Text;


namespace QuanLyHosting.Data
{
    internal class KhachHang
    {
        [Key] public int ID { get; set; }
        [Required] public string HoVaTen { get; set; }
        public string DienThoai { get; set; }
        public string Email { get; set; }
        public virtual ICollection<HoaDon> HoaDons { get; set; }
        public virtual ICollection<GiaHanTaiKhoan> GiaHanTaiKhoans { get; set; }
    }
}
