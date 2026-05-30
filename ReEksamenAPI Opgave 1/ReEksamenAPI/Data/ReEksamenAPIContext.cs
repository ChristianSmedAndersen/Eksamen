using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ReEksamenAPI.Models;

namespace ReEksamenAPI.Data
{
    public class ReEksamenAPIContext : DbContext
    {
        public ReEksamenAPIContext (DbContextOptions<ReEksamenAPIContext> options)
            : base(options)
        {
        }

        public DbSet<ReEksamenAPI.Models.Film> Film { get; set; } = default!;
    }
}
