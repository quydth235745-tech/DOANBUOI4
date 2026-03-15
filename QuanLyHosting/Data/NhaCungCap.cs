using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace QuanLyHosting.Data
{
    internal class NhaCungCap
    {
        [Key] public int ID { get; set; }
        [Required] public string TenNhaCungCap { get; set; } // iNET, Mắt Bão, Amazon...

        // Một nhà cung cấp có nhiều gói Hosting
        public virtual ICollection<GoiHosting> GoiHostings { get; set; }
    }
}
