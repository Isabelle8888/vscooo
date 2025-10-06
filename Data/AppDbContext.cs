using Microsoft.EntityFrameworkCore;
using VscoApi.Models;
using System;

namespace VscoApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Foto> Fotos { get; set; }
    }
}
