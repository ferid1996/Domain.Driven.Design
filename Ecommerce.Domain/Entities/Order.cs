using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Domain.Entities
{
    public class Order
    {
        public Guid Id { get; private set; }
        public DateTime OrderDate { get; private set; }
        public decimal TotalPrice { get; private set; } 

        private readonly List<OrderItem> _items = new();
        public IReadOnlyCollection<OrderItem> Items => _items;

        public Order()
        {
            Id = Guid.NewGuid();
            OrderDate = DateTime.UtcNow;
        }


        //Ama hesaplama Order'ın içindeyse, ürün eklendiği an toplam fiyat otomatik ve mecburi olarak güncellenir. Hata yapma şansın sıfıra iner.
        public void AddProduct(Product product, int quantity)
        {
            // İş Kuralı: Stok kontrolü burada yapılabilir
            if (quantity <= 0) throw new Exception("Miktar 0'dan büyük olmalı.");

            var item = new OrderItem(product.Id, quantity, product.Price);
            _items.Add(item);

            // Toplam tutarı güncelle
            CalculateTotalPrice();
        }

        private void CalculateTotalPrice()
        {
            TotalPrice = _items.Sum(x => x.Price * x.Quantity);
        }
    }
}
