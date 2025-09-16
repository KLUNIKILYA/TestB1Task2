using Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.SqlServer.Server;

namespace Data
{
    public class WebDbContext : DbContext
    {
        public WebDbContext(DbContextOptions<WebDbContext> options) : base(options)
        {
        }

        public DbSet<TrialBalanceFile> TrialBalanceFiles { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<BalanceEntry> BalanceEntries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<BalanceEntry>()
                .HasOne(entry => entry.TrialBalanceFile)
                .WithMany(file => file.BalanceEntries)
                .HasForeignKey(entry => entry.TrialBalanceFileId); 

            modelBuilder.Entity<BalanceEntry>()
                .HasOne(entry => entry.Account) 
                .WithMany()
                .HasForeignKey(entry => entry.AccountId);

            modelBuilder.Entity<Account>()
                .HasOne(account => account.Parent) 
                .WithMany() 
                .HasForeignKey(account => account.ParentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

