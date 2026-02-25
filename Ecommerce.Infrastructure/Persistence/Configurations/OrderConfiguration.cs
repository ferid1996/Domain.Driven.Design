using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Ecommerce.Domain.Entities;

namespace Ecommerce.Infrastructure.Persistence.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("Orders");
            builder.HasKey(o => o.Id);

            // OrderItem'ları "Owned Entity" olarak yapılandırıyoruz
            builder.OwnsMany(o => o.Items, io =>
            {
                io.ToTable("OrderItems"); // Ayrı bir tabloda tut ama Order'a ait olsun
                io.WithOwner().HasForeignKey("OrderId");
                io.Property(x => x.Price).HasColumnType("decimal(18,2)");
            });
        }
    }
}
