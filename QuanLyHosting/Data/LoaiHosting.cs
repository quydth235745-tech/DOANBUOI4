using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace QuanLyHosting.Data
{
    internal class LoaiHosting
    {
        [Key] public int ID { get; set; }
        [Required] public string TenLoai { get; set; }
        public virtual ICollection<GoiHosting> GoiHostings { get; set; }
    }
}
