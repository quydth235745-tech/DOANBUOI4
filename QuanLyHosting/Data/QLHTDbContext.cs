using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;


namespace QuanLyHosting.Data
{
    internal class QLHTDbContext : DbContext
    {
        public DbSet<NhanVien> NhanVien { get; set; }
        public DbSet<KhachHang> KhachHang { get; set; }
        public DbSet<LoaiHosting> LoaiHosting { get; set; }
        public DbSet<GoiHosting> GoiHosting { get; set; }
        public DbSet<TenMien> TenMien { get; set; }
        public DbSet<HoaDon> HoaDon { get; set; }
        public DbSet<ChiTietHoaDon> ChiTietHoaDon { get; set; }
        public DbSet<GiaHanTaiKhoan> GiaHanTaiKhoan { get; set; }
        public DbSet<Website> Website { get; set; }
        public DbSet<NhaCungCap> NhaCungCap { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Data Source=.\\SQLEXPRESS;" +
                    "Initial Catalog=QLHT;" +
                    "Integrated Security=True;" +
                    "TrustServerCertificate=True"
                );
            }
        }
        }
}
