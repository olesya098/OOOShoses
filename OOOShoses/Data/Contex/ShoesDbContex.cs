using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace OOOShoses.Data
{
    public partial class ShoesDbContex : DbContext
    {
        public ShoesDbContex()
            : base("name=ShoesDbContex")
        {
        }

        public virtual DbSet<Categorie> Categories { get; set; }
        public virtual DbSet<Manufacturer> Manufacturers { get; set; }
        public virtual DbSet<OrderDetail> OrderDetails { get; set; }
        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<PickupPoint> PickupPoints { get; set; }
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<Role> Roles { get; set; }
        public virtual DbSet<Suppliere> Supplieres { get; set; }
        public virtual DbSet<User> Users { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Categorie>()
                .Property(e => e.Name)
                .IsFixedLength();

            modelBuilder.Entity<Categorie>()
                .HasMany(e => e.Products)
                .WithOptional(e => e.Categorie)
                .WillCascadeOnDelete();

            modelBuilder.Entity<Manufacturer>()
                .Property(e => e.Name)
                .IsFixedLength();

            modelBuilder.Entity<Manufacturer>()
                .HasMany(e => e.Products)
                .WithOptional(e => e.Manufacturer)
                .WillCascadeOnDelete();

            modelBuilder.Entity<Order>()
                .HasMany(e => e.OrderDetails)
                .WithOptional(e => e.Order)
                .WillCascadeOnDelete();

            modelBuilder.Entity<PickupPoint>()
                .HasMany(e => e.Orders)
                .WithOptional(e => e.PickupPoint)
                .WillCascadeOnDelete();

            modelBuilder.Entity<Role>()
                .Property(e => e.Name)
                .IsFixedLength();

            modelBuilder.Entity<Role>()
                .HasMany(e => e.Users)
                .WithOptional(e => e.Role)
                .WillCascadeOnDelete();

            modelBuilder.Entity<Suppliere>()
                .Property(e => e.Name)
                .IsFixedLength();

            modelBuilder.Entity<Suppliere>()
                .HasMany(e => e.Products)
                .WithOptional(e => e.Suppliere)
                .WillCascadeOnDelete();

            modelBuilder.Entity<User>()
                .HasMany(e => e.Orders)
                .WithOptional(e => e.User)
                .WillCascadeOnDelete();
        }
    }
}
