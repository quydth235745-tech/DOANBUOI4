using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace QuanLyHosting.Data
{
    internal class Website
    {
        [Key] public int ID { get; set; }
        public string TenMienCuaKhach { get; set; }
        public string IP_Server { get; set; }
        public int KhachHangID { get; set; }
        public virtual KhachHang KhachHang { get; set; }
    }
}
