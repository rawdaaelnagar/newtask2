using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client.Extensibility;
using newtask2.models;

namespace newtask2
{
    internal class salesdb:DbContext
    {
        public DbSet<product> Products { get; set; }
        public DbSet<customer> Customers { get; set; }

        public DbSet<store> Stores { get; set; }
        public DbSet<sale> Sales { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\ProjectModels;Initial Catalog=master;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False")
        ;
        }
        
    }
}
