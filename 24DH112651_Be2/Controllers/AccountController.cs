using _24DH112651_Be2.Models;
using _24DH112651_Be2.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

// Namespace của bạn
namespace _24DH112651_Be2.Controllers
{
    // BẮT ĐẦU CLASS
    public class AccountController : Controller
    {
        private MyStoreEntities db = new MyStoreEntities();

        // 1. REGISTER (GET)
        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }

        // 2. REGISTER (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterVM model)
        {
            if (ModelState.IsValid)
            {
                var existingUser = db.Users.SingleOrDefault(u => u.Username == model.Username);
                if (existingUser != null)
                {
                    ModelState.AddModelError("Username", "Tên đăng nhập này đã tồn tại!");
                }
                else
                {
                    var user = new User
                    {
                        Username = model.Username,
                        Password = model.Password, // Nên mã hóa mật khẩu
                        UserRole = "Customer"
                    };
                    db.Users.Add(user);

                    var customer = new Customer
                    {
                        CustomerName = model.CustomerName,
                        CustomerEmail = model.CustomerEmail,
                        CustomerPhone = model.CustomerPhone,
                        CustomerAddress = model.CustomerAddress,
                        Username = model.Username
                    };
                    db.Customers.Add(customer);

                    db.SaveChanges();
                    return RedirectToAction("Index", "Home");
                }
            }
            return View(model);
        }

        // 3. LOGIN (GET)
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        // 4. LOGIN (POST) - CODE QUAN TRỌNG
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginVM model)
        {
            if (ModelState.IsValid)
            {
                var user = db.Users.SingleOrDefault(u =>
                    u.Username.Equals(model.Username, StringComparison.OrdinalIgnoreCase) &&
                    u.Password == model.Password &&
                    u.UserRole.Equals("Customer", StringComparison.OrdinalIgnoreCase)
                );

                if (user != null)
                {
                    // LƯU LẠI VÀO SESSION (QUAN TRỌNG)
                    Session["Username"] = user.Username;
                    Session["UserRole"] = user.UserRole.Trim(); // <-- Lưu Role vào Session

                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng.");
                }
            }
            return View(model);
        }

        // 5. LOGOUT
        public ActionResult Logout()
        {
            Session.Clear();
            FormsAuthentication.SignOut(); // Xóa cả cookie (nếu có)
            return RedirectToAction("Index", "Home");
        }

        // 6. PROFILE INFO (GET)
        // (Action này sẽ được gọi khi bấm "Thông tin tài khoản")
        [HttpGet]
        public ActionResult ProfileInfo()
        {
            // Kiểm tra xem đã đăng nhập Customer chưa
            if (Session["UserRole"] == null || !Session["UserRole"].ToString().Equals("Customer", StringComparison.OrdinalIgnoreCase))
            {
                // Nếu chưa, bắt đăng nhập
                return RedirectToAction("Login");
            }

            var username = Session["Username"].ToString();
            var customer = db.Customers.SingleOrDefault(c => c.Username == username);

            if (customer == null)
            {
                return RedirectToAction("Index", "Home");
            }

            // Tạo ProfileVM
            var model = new ProfileVM
            {
                Username = customer.Username,
                CustomerName = customer.CustomerName,
                CustomerPhone = customer.CustomerPhone,
                CustomerEmail = customer.CustomerEmail,
                CustomerAddress = customer.CustomerAddress
            };

            return View(model); // Trả về View với model là ProfileVM
        }

        // 7. EDIT PROFILE (POST) - DÙNG ĐỂ NHẬN CẬP NHẬT
        // (Action này sẽ được gọi khi bấm nút "Cập nhật")
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditProfile(ProfileVM model)
        {
            if (Session["UserRole"] == null || !Session["UserRole"].ToString().Equals("Customer", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Login");
            }

            if (ModelState.IsValid)
            {
                string username = Session["Username"].ToString();
                var customer = db.Customers.SingleOrDefault(c => c.Username == username);

                customer.CustomerName = model.CustomerName;
                customer.CustomerPhone = model.CustomerPhone;
                customer.CustomerEmail = model.CustomerEmail;
                customer.CustomerAddress = model.CustomerAddress;

                db.SaveChanges();
                ViewBag.SuccessMessage = "Cập nhật thông tin thành công!";
            }

            // Trả về View "ProfileInfo.cshtml" với model đã được cập nhật
            return View("ProfileInfo", model);
        }

    } // <-- KẾT THÚC CLASS
}