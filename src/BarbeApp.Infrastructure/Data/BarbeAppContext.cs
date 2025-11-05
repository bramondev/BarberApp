using BarbeApp.Domain.Entities;
using BarbeApp.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarbeApp.Infrastructure.Data
{
    
    public class BarbeAppContext : IdentityDbContext<ApplicationUser>
    {
        public BarbeAppContext(DbContextOptions<BarbeAppContext> options) : base(options) { }

        public DbSet<Agendamento> Agendamentos { get; set; }
        public DbSet<Cliente> Clientes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            

            
            base.OnModelCreating(modelBuilder);
        }
    }
}
