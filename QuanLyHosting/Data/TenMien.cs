using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace QuanLyHosting.Data
{
    internal class TenMien
    {
        [Key] public int ID { get; set; }
        [Required] public string TenDuoi { get; set; }
        public decimal DonGia { get; set; }
        public string NhaCungCap { get; set; }
    }
}
