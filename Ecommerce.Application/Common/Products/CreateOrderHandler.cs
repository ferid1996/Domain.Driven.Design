using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Application.Common.Orders;
using Ecommerce.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Application.Common.Products
{
    public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, Guid>
    {
        private readonly IApplicationDbContext _context;

        public CreateOrderHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            // 1. Veritabanından gönderilen tüm ürünleri tek seferde çek (Performans)
            var products = await _context.Products
                .Where(p => request.ProductIds.Contains(p.Id))
                .ToListAsync(cancellationToken);

            if (!products.Any())
                throw new Exception("Seçilen ürünler bulunamadı.");

            // 2. Sipariş (Aggregate Root) nesnesini oluştur
            var order = new Order();

            // 3. Ürünleri siparişe ekle (İş mantığı Order içinde çalışır)
            foreach (var product in products)
            {
                order.AddProduct(product, 1); // Varsayılan 1 adet
            }

            // 4. Kaydet
            _context.Orders.Add(order);
            await _context.SaveChangesAsync(cancellationToken);

            return order.Id;
        }
    }
}
