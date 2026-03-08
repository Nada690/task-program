using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;  // لازم تضف السطر ده عشان الـ Include و ThenInclude

namespace EcommerceSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            using (var context = new ApplicationDbContext())
            {
                // 1. إضافة تصنيف
                var electronics = new Category { Name = "إلكترونيات" };
                context.Categories.Add(electronics);
                context.SaveChanges();
                Console.WriteLine("✅ تم إضافة تصنيف إلكترونيات");

                // 2. إضافة منتج
                var mobile = new Product
                {
                    Name = "موبايل سامسونج",
                    Price = 5000,
                    CategoryId = electronics.Id
                };
                context.Products.Add(mobile);
                context.SaveChanges();
                Console.WriteLine("✅ تم إضافة منتج موبايل");

                // 3. إضافة عميل
                var customer = new Customer
                {
                    Name = "أحمد محمد",
                    Email = "ahmed@email.com"
                };
                context.Customers.Add(customer);
                context.SaveChanges();
                Console.WriteLine("✅ تم إضافة عميل");

                // 4. إضافة أوردر
                var order = new Order
                {
                    OrderDate = DateTime.Now,
                    CustomerId = customer.Id
                };
                context.Orders.Add(order);
                context.SaveChanges();
                Console.WriteLine("✅ تم إضافة أوردر");

                // 5. إضافة تفاصيل الأوردر (المنتج في الأوردر)
                var orderDetail = new OrderDetail
                {
                    OrderId = order.Id,
                    ProductId = mobile.Id,
                    Quantity = 2
                };
                context.OrderDetails.Add(orderDetail);
                context.SaveChanges();
                Console.WriteLine("✅ تم إضافة 2 موبايل في الأوردر");

                // 6. عرض البيانات (الكود الصحيح)
                Console.WriteLine("\n📋 ----- البيانات المحفوظة -----");
                var savedOrder = context.Orders
                    .Include(o => o.Customer)
                    .Include(o => o.OrderDetails)
                        .ThenInclude(od => od.Product)  // ✅ هنا بقى صح
                    .FirstOrDefault();

                if (savedOrder != null)
                {
                    Console.WriteLine($"🔹 الأوردر رقم: {savedOrder.Id}");
                    Console.WriteLine($"🔹 العميل: {savedOrder.Customer?.Name ?? "لا يوجد"}");
                    Console.WriteLine($"🔹 التاريخ: {savedOrder.OrderDate}");

                    foreach (var detail in savedOrder.OrderDetails)
                    {
                        Console.WriteLine($"   🛒 منتج: {detail.Product?.Name ?? "لا يوجد"}, الكمية: {detail.Quantity}, السعر: {detail.Product?.Price ?? 0}");
                    }
                }
                else
                {
                    Console.WriteLine("لا توجد أوردرات بعد");
                }
            }

            Console.WriteLine("\n👋 اضغط أي مفتاح للخروج...");
            Console.ReadKey();
        }
    }
}