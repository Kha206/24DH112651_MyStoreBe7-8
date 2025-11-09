using _24DH112651_Be2.Models;
using _24DH112651_Be2.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity; // <-- CẦN THIẾT

// Đổi namespace
namespace _24DH112651_Be2.Controllers
{
    public class OrderController : Controller
    {
        private MyStoreEntities db = new MyStoreEntities();

        // (Giữ nguyên Checkout GET và POST)

        // GET: Order/Checkout
        [HttpGet]
        public ActionResult Checkout()
        {
            var cart = Session["Cart"] as Cart;
            if (cart == null || !cart.Items.Any())
            {
                return RedirectToAction("Index", "Home");
            }
            if (Session["UserRole"] == null || !Session["UserRole"].ToString().Equals("Customer", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Login", "Account");
            }
            var username = Session["Username"].ToString();
            var customer = db.Customers.SingleOrDefault(c => c.Username == username);
            if (customer == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var model = new CheckoutVM
            {
                CartItems = cart.Items.ToList(),
                TotalAmount = cart.TotalValue(),
                CustomerID = customer.CustomerID,
                Username = customer.Username,
                ShippingAddress = customer.CustomerAddress
            };
            return View(model);
        }

        // POST: Order/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Checkout(CheckoutVM model)
        {
            var cart = Session["Cart"] as Cart;
            var username = Session["Username"].ToString();
            var customer = db.Customers.SingleOrDefault(c => c.Username == username);

            if (!ModelState.IsValid || cart == null || !cart.Items.Any() || customer == null)
            {
                model.CartItems = cart.Items.ToList();
                model.TotalAmount = cart.TotalValue();
                return View(model);
            }

            var order = new Order
            {
                CustomerID = customer.CustomerID,
                OrderDate = DateTime.Now,
                TotalAmount = cart.TotalValue(),
                ShippingAddress = model.ShippingAddress,
                PaymentMethod = model.PaymentMethod,
                DeliveryMethod = model.ShippingMethod,
                PaymentStatus = "Chưa thanh toán"
            };

            // CHỈ LƯU NHỮNG CỘT CÓ TRONG MODEL
            order.OrderDetails = cart.Items.Select(item => new OrderDetail
            {
                ProductID = item.ProductID,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                // KHÔNG GÁN TotalPrice Ở ĐÂY NỮA
            }).ToList();

            db.Orders.Add(order);
            db.SaveChanges();

            Session["Cart"] = null;

            return RedirectToAction("OrderSuccess", new { id = order.OrderID });
        }

        // GET: Order/OrderSuccess - ĐÃ SỬA LỖI FINAL CHO MAPPING (KHÔNG CÓ VÒNG LẶP FOREACH)
        public ActionResult OrderSuccess(int id)
        {
            // Tải Order và OrderDetails và Product
            // Cách này an toàn nhất, View sẽ dùng cú pháp @((item.TotalPrice ?? 0).ToString("N0")) để tránh lỗi
            var order = db.Orders
                          .Where(o => o.OrderID == id)
                          .Include(o => o.OrderDetails.Select(od => od.Product)) // Tải Product
                          .SingleOrDefault();


            if (order == null)
            {
                return RedirectToAction("Index", "Home");
            }

            // ĐÃ XÓA VÒNG LẶP FOREACH GÂY LỖI
            return View(order);
        }

        // NEW ACTION: LỊCH SỬ MUA HÀNG (OrderHistory) - ĐÃ SỬA LỖI TẢI PRODUCT
        public ActionResult OrderHistory()
        {
            if (Session["UserRole"] == null || !Session["UserRole"].ToString().Equals("Customer", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Login", "Account");
            }

            var username = Session["Username"].ToString();
            var customer = db.Customers.SingleOrDefault(c => c.Username == username);

            if (customer == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Truy vấn và Tải Product (vì View cần tên sản phẩm nếu người dùng muốn xem chi tiết)
            var orders = db.Orders
                           .Where(o => o.CustomerID == customer.CustomerID)
                           .OrderByDescending(o => o.OrderDate)
                           .Include(o => o.OrderDetails.Select(od => od.Product)) // Tải Product
                           .ToList();

            return View(orders);
        }
    }
}