using Microsoft.EntityFrameworkCore;
using Veebipood.Models;

namespace Veebipood.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Address> Addresses => Set<Address>();
        public DbSet<ContactInfo> ContactInfos => Set<ContactInfo>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Invoice> Invoices => Set<Invoice>();
        public DbSet<InvoiceLine> InvoiceLines => Set<InvoiceLine>();
        public DbSet<PaymentStatus> PaymentStatuses => Set<PaymentStatus>();

        protected override void OnModelCreating(ModelBuilder mb)
        {
            base.OnModelCreating(mb);

            mb.Entity<Category>()
              .Property(x => x.Name).IsRequired().HasMaxLength(100);

            mb.Entity<Product>()
              .Property(x => x.Name).IsRequired().HasMaxLength(200);
            mb.Entity<Product>()
              .Property(x => x.Price).HasColumnType("decimal(18,2)");

            mb.Entity<Address>()
              .Property(x => x.Street).HasMaxLength(200);
            mb.Entity<Address>()
              .Property(x => x.House).HasMaxLength(50);
            mb.Entity<Address>()
              .Property(x => x.City).HasMaxLength(100);
            mb.Entity<Address>()
              .Property(x => x.PostalCode).HasMaxLength(20);

            mb.Entity<ContactInfo>()
              .Property(x => x.Phone).HasMaxLength(50);
            mb.Entity<ContactInfo>()
              .Property(x => x.Email).HasMaxLength(200);

            mb.Entity<Customer>()
              .Property(x => x.Name).IsRequired().HasMaxLength(150);

            mb.Entity<PaymentStatus>()
              .Property(x => x.PaidAmount).HasColumnType("decimal(18,2)");

            mb.Entity<Invoice>()
              .Property(x => x.TotalAmount).HasColumnType("decimal(18,2)");

            mb.Entity<InvoiceLine>()
              .Property(x => x.UnitPrice).HasColumnType("decimal(18,2)");
            mb.Entity<InvoiceLine>()
              .Property(x => x.LineTotal).HasColumnType("decimal(18,2)");

            // Relations
            mb.Entity<Product>()
              .HasOne(p => p.Category)
              .WithMany(c => c.Products)
              .HasForeignKey(p => p.CategoryId)
              .OnDelete(DeleteBehavior.Restrict);

            mb.Entity<Customer>()
              .HasOne(c => c.ContactInfo)
              .WithMany()
              .HasForeignKey(c => c.ContactInfoId)
              .OnDelete(DeleteBehavior.Restrict);

            mb.Entity<Customer>()
              .HasOne(c => c.Address)
              .WithMany()
              .HasForeignKey(c => c.AddressId)
              .OnDelete(DeleteBehavior.Restrict);

            mb.Entity<Invoice>()
              .HasOne(i => i.Customer)
              .WithMany(c => c.Invoices)
              .HasForeignKey(i => i.CustomerId)
              .OnDelete(DeleteBehavior.Cascade);

            mb.Entity<Invoice>()
              .HasOne(i => i.PaymentStatus)
              .WithMany()
              .HasForeignKey(i => i.PaymentStatusId)
              .OnDelete(DeleteBehavior.Cascade);

            mb.Entity<InvoiceLine>()
              .HasOne(l => l.Invoice)
              .WithMany(i => i.Lines)
              .HasForeignKey(l => l.InvoiceId)
              .OnDelete(DeleteBehavior.Cascade);

            mb.Entity<InvoiceLine>()
              .HasOne(l => l.Product)
              .WithMany()
              .HasForeignKey(l => l.ProductId)
              .OnDelete(DeleteBehavior.Restrict);
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // Автоматически пересчитываем LineTotal и Invoice.TotalAmount
            foreach (var entry in ChangeTracker.Entries<InvoiceLine>())
            {
                if (entry.State is EntityState.Added or EntityState.Modified)
                {
                    var product = Products.Find(entry.Entity.ProductId);
                    entry.Entity.UnitPrice = product?.Price ?? entry.Entity.UnitPrice;
                    entry.Entity.LineTotal = entry.Entity.UnitPrice * entry.Entity.Quantity;
                }
            }

            foreach (var invoice in ChangeTracker.Entries<Invoice>()
                         .Where(e => e.State is EntityState.Added or EntityState.Modified)
                         .Select(e => e.Entity))
            {
                Entry(invoice).Collection(i => i.Lines).Load();
                invoice.TotalAmount = invoice.Lines.Sum(l => l.LineTotal);
            }

            return base.SaveChangesAsync(cancellationToken);
        }
    }
}
