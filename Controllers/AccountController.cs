using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using Web_Badminton.Helpers;
using Web_Badminton.ViewModels;
using Web_Badminton.Repositories;
using Web_Badminton.Models;

namespace Web_Badminton.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public AccountController()
        {
            _unitOfWork = new UnitOfWork();
        }

        public AccountController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        private string CurrentEmail
        {
            get { return Session["Username"] as string ?? ""; }
        }

        private int CurrentUserId
        {
            get
            {
                object val = Session["UserId"];
                return val != null ? (int)val : 0;
            }
        }

        private string CurrentUserRole
        {
            get { return Session["UserRole"] as string ?? ""; }
        }

        private bool IsUserLoggedIn
        {
            get { return User != null && User.Identity.IsAuthenticated; }
        }

        [HttpGet]
        [AllowAnonymous]
        public ActionResult Login(string returnUrl = "")
        {
            if (IsUserLoggedIn)
            {
                string role = CurrentUserRole;
                if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                    return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
                return RedirectToAction("Index", "Home");
            }

            var model = new LoginViewModel { ReturnUrl = returnUrl };
            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model, string returnUrl = "")
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var user = _unitOfWork.Users.Find(u =>
                    u.Email == model.Email && u.IsActive).FirstOrDefault();

                if (user == null)
                {
                    ModelState.AddModelError("", "Email hoặc mật khẩu không đúng.");
                    return View(model);
                }

                if (user.Password != model.Password)
                {
                    ModelState.AddModelError("", "Email hoặc mật khẩu không đúng.");
                    return View(model);
                }

                string roleName = user.RoleName ?? "Customer";

                Session["UserId"] = user.UserID;
                Session["Username"] = user.Email;
                Session["FullName"] = user.FullName;
                Session["UserRole"] = roleName;
                Session["AvatarUrl"] = user.Avatar;

                FormsAuthentication.SetAuthCookie(user.Email, model.RememberMe);

                if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                {
                    return Redirect(model.ReturnUrl);
                }

                if (roleName.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                {
                    return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
                }

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Đã xảy ra lỗi: " + ex.Message);
                return View(model);
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public ActionResult Register()
        {
            if (IsUserLoggedIn)
                return RedirectToAction("Index", "Home");
            return View(new RegisterViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                bool emailExists = _unitOfWork.Users.Any(u => u.Email == model.Email);
                if (emailExists)
                {
                    ModelState.AddModelError("Email", "Email đã được sử dụng.");
                    return View(model);
                }

                var newUser = new User
                {
                    Email = model.Email,
                    Password = model.Password,
                    FullName = model.FullName,
                    Phone = model.Phone,
                    Address = model.Address,
                    RoleName = "Customer",
                    IsActive = true,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                _unitOfWork.Users.Add(newUser);
                _unitOfWork.Save();

                TempData["SuccessMessage"] = "Đăng ký thành công! Vui lòng đăng nhập.";
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Đã xảy ra lỗi: " + ex.Message);
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public ActionResult LogoutConfirm()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        [Authorize]
        public new ActionResult Profile()
        {
            try
            {
                int userId = CurrentUserId;
                if (userId == 0)
                    return RedirectToAction("Login");

                var user = _unitOfWork.Users.GetById(userId);
                if (user == null)
                    return RedirectToAction("Login");

                var model = new ProfileViewModel
                {
                    UserID = user.UserID,
                    Email = user.Email,
                    FullName = user.FullName,
                    Phone = user.Phone,
                    Address = user.Address,
                    Avatar = user.Avatar,
                    Gender = user.Gender,
                    Country = user.Country,
                    City = user.City,
                    BirthDate = user.BirthDate,
                    CreatedAt = user.CreatedAt
                };

                return View(model);
            }
            catch
            {
                return View(new ProfileViewModel());
            }
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public new ActionResult Profile(ProfileViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                int userId = CurrentUserId;
                if (userId == 0)
                    return RedirectToAction("Login");

                var user = _unitOfWork.Users.GetById(userId);
                if (user == null)
                    return RedirectToAction("Login");

                if (user.Email != model.Email)
                {
                    bool emailExists = _unitOfWork.Users.Any(u => u.Email == model.Email && u.UserID != userId);
                    if (emailExists)
                    {
                        ModelState.AddModelError("Email", "Email đã được sử dụng.");
                        return View(model);
                    }
                }

                user.FullName = model.FullName;
                user.Phone = model.Phone;
                user.Address = model.Address;
                user.Email = model.Email;
                user.Gender = model.Gender;
                user.Country = model.Country;
                user.City = model.City;
                user.BirthDate = model.BirthDate;
                user.UpdatedAt = DateTime.Now;

                if (Request.Files.Count > 0)
                {
                    var file = Request.Files[0];
                    if (file != null && file.ContentLength > 0)
                    {
                        string imageUrl = ImageHelper.SaveUploadedFile(file, "avatars");
                        if (!string.IsNullOrEmpty(imageUrl))
                        {
                            ImageHelper.DeleteFile(user.Avatar);
                            user.Avatar = imageUrl;
                            Session["AvatarUrl"] = imageUrl;
                        }
                    }
                }

                _unitOfWork.Users.Update(user);
                _unitOfWork.Save();

                Session["FullName"] = user.FullName;

                TempData["SuccessMessage"] = "Cập nhật hồ sơ thành công!";
                return RedirectToAction("Profile");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Đã xảy ra lỗi: " + ex.Message);
                return View(model);
            }
        }

        [HttpGet]
        [Authorize]
        public ActionResult ChangePassword()
        {
            return View(new ChangePasswordViewModel());
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                int userId = CurrentUserId;
                if (userId == 0)
                    return RedirectToAction("Login");

                var user = _unitOfWork.Users.GetById(userId);
                if (user == null)
                    return RedirectToAction("Login");

                if (user.Password != model.OldPassword)
                {
                    ModelState.AddModelError("OldPassword", "Mật khẩu hiện tại không đúng.");
                    return View(model);
                }

                user.Password = model.NewPassword;
                user.UpdatedAt = DateTime.Now;

                _unitOfWork.Users.Update(user);
                _unitOfWork.Save();

                TempData["SuccessMessage"] = "Đổi mật khẩu thành công!";
                return RedirectToAction("ChangePassword");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Đã xảy ra lỗi: " + ex.Message);
                return View(model);
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public ActionResult ForgotPassword()
        {
            return View(new ForgotPasswordViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var result = new ForgotPasswordResultViewModel { Email = model.Email };

                var user = _unitOfWork.Users.Find(u => u.Email == model.Email && u.IsActive).FirstOrDefault();

                if (user != null)
                {
                    string newPassword = PasswordHelper.GenerateRandomPassword(12);
                    user.Password = newPassword;
                    user.UpdatedAt = DateTime.Now;
                    _unitOfWork.Users.Update(user);
                    _unitOfWork.Save();
                }

                result.Success = true;
                result.Message = "Nếu email tồn tại trong hệ thống, mật khẩu mới đã được gửi về email của bạn.";
                return View("ForgotPasswordResult", result);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Đã xảy ra lỗi: " + ex.Message);
                return View(model);
            }
        }

        [HttpGet]
        [Authorize]
        public ActionResult Orders(int page = 1, string status = "")
        {
            try
            {
                var model = new OrderListViewModel
                {
                    StatusFilter = status,
                    Pagination = new PaginationViewModel { PageNumber = page }
                };

                int userId = CurrentUserId;
                if (userId == 0)
                    return RedirectToAction("Login");

                var query = _unitOfWork.Orders.Find(o => o.UserID == userId);

                if (!string.IsNullOrEmpty(status))
                {
                    query = query.Where(o => o.OrderStatus == status);
                }

                var totalItems = query.Count();
                var orders = query.OrderByDescending(o => o.CreatedAt)
                    .Skip((page - 1) * 12)
                    .Take(12)
                    .Select(o => new OrderViewModel
                    {
                        OrderID = o.OrderID,
                        OrderCode = o.OrderCode,
                        CustomerName = o.CustomerName,
                        CustomerEmail = o.CustomerEmail,
                        CustomerPhone = o.CustomerPhone,
                        CreatedAt = o.CreatedAt,
                        TotalAmount = o.TotalAmount,
                        OrderStatus = o.OrderStatus,
                        ShippingAddress = o.ShippingAddress,
                        Note = o.Note,
                        PaymentMethod = o.PaymentMethod,
                        PaymentStatus = o.PaymentStatus,
                        ShippingFee = o.ShippingFee,
                        DiscountAmount = o.DiscountAmount,
                        ItemCount = o.OrderDetails.Count
                    }).ToList();

                model.Orders = orders;
                model.Pagination = PaginationViewModel.Create(totalItems, page, 12);

                return View(model);
            }
            catch
            {
                return View(new OrderListViewModel());
            }
        }

        [HttpGet]
        [Authorize]
        public ActionResult OrderDetails(int id)
        {
            try
            {
                int userId = CurrentUserId;
                var order = _unitOfWork.Orders.GetById(id);

                if (order == null || order.UserID != userId)
                    return HttpNotFound();

                var model = new OrderDetailPageViewModel
                {
                    Order = new OrderViewModel
                    {
                        OrderID = order.OrderID,
                        OrderCode = order.OrderCode,
                        CustomerName = order.CustomerName,
                        CustomerEmail = order.CustomerEmail,
                        CustomerPhone = order.CustomerPhone,
                        CreatedAt = order.CreatedAt,
                        TotalAmount = order.TotalAmount,
                        OrderStatus = order.OrderStatus,
                        ShippingAddress = order.ShippingAddress,
                        Note = order.Note,
                        PaymentMethod = order.PaymentMethod,
                        PaymentStatus = order.PaymentStatus,
                        ShippingFee = order.ShippingFee,
                        DiscountAmount = order.DiscountAmount
                    },
                    OrderDetails = order.OrderDetails.Select(od => new OrderDetailViewModel
                    {
                        OrderDetailID = od.OrderDetailID,
                        OrderID = od.OrderID,
                        ProductID = od.ProductID,
                        ProductName = od.ProductName,
                        Quantity = od.Quantity,
                        UnitPrice = od.UnitPrice,
                        SubTotal = od.SubTotal
                    }).ToList()
                };

                return View(model);
            }
            catch
            {
                return HttpNotFound();
            }
        }

        [HttpPost]
        [AllowAnonymous]
        public ActionResult AddToCart(AddToCartViewModel model)
        {
            try
            {
                var product = _unitOfWork.Products.GetById(model.ProductId);
                if (product == null)
                    return Json(new { success = false, message = "Sản phẩm không tồn tại" });

                if (!product.IsActive)
                    return Json(new { success = false, message = "Sản phẩm không khả dụng" });

                if (product.Quantity < model.Quantity)
                    return Json(new { success = false, message = "Không đủ hàng trong kho" });

                string imageUrl = "";
                var defaultImage = product.ProductImages.OrderBy(i => i.DisplayOrder).FirstOrDefault();
                if (defaultImage != null)
                    imageUrl = defaultImage.ImageUrl;

                decimal? salePrice = product.SalePrice.HasValue && product.SalePrice.Value > 0 ? product.SalePrice : null;

                var cart = SessionHelper.AddToCart(
                    product.ProductID,
                    product.ProductName,
                    imageUrl,
                    product.Price,
                    salePrice,
                    model.Quantity,
                    product.Quantity,
                    product.SKU
                );

                return Json(new
                {
                    success = true,
                    message = "Đã thêm vào giỏ hàng",
                    totalItems = cart.TotalItems,
                    totalQuantity = cart.TotalQuantity,
                    totalAmount = cart.TotalAmount
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        [HttpPost]
        [AllowAnonymous]
        public ActionResult UpdateCartItem(UpdateCartViewModel model)
        {
            try
            {
                var cart = SessionHelper.UpdateQuantity(model.ProductId, model.Quantity);
                return Json(new
                {
                    success = true,
                    totalItems = cart.TotalItems,
                    totalQuantity = cart.TotalQuantity,
                    totalAmount = cart.TotalAmount
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [AllowAnonymous]
        public ActionResult RemoveFromCart(int productId)
        {
            try
            {
                var cart = SessionHelper.RemoveFromCart(productId);
                return Json(new
                {
                    success = true,
                    totalItems = cart.TotalItems,
                    totalQuantity = cart.TotalQuantity,
                    totalAmount = cart.TotalAmount
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public ActionResult GetCartSummary()
        {
            var cart = SessionHelper.GetCart();
            return Json(new
            {
                totalItems = cart.TotalItems,
                totalQuantity = cart.TotalQuantity,
                totalAmount = cart.TotalAmount
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        [Authorize]
        public ActionResult Checkout()
        {
            var cart = SessionHelper.GetCart();
            if (cart.Items == null || cart.Items.Count == 0)
            {
                TempData["ErrorMessage"] = "Giỏ hàng trống.";
                return RedirectToAction("Index", "Cart");
            }

            var model = new CheckoutViewModel
            {
                CartItems = cart.Items,
                TotalAmount = cart.TotalAmount,
                ShippingFee = 0,
                FullName = Session["FullName"] as string ?? "",
                Email = User.Identity.Name
            };
            model.GrandTotal = model.TotalAmount + model.ShippingFee;

            int userId = CurrentUserId;
            var user = _unitOfWork.Users.GetById(userId);
            if (user != null)
            {
                model.Phone = user.Phone;
                model.Address = user.Address;
                model.Email = user.Email;
            }

            return View(model);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult Checkout(CheckoutViewModel model)
        {
            var cart = SessionHelper.GetCart();
            if (cart.Items == null || cart.Items.Count == 0)
            {
                TempData["ErrorMessage"] = "Giỏ hàng trống.";
                return RedirectToAction("Index", "Cart");
            }

            model.CartItems = cart.Items;
            model.TotalAmount = cart.TotalAmount;
            model.GrandTotal = model.TotalAmount + model.ShippingFee;

            if (!ModelState.IsValid)
                return View(model);

            try
            {
                int userId = CurrentUserId;

                var order = new Order
                {
                    OrderCode = "ORD" + DateTime.Now.ToString("yyyyMMddHHmmss") + new Random().Next(100, 999),
                    UserID = userId,
                    CustomerName = model.FullName,
                    CustomerPhone = model.Phone,
                    CustomerEmail = model.Email,
                    ShippingAddress = model.Address,
                    TotalAmount = model.TotalAmount,
                    ShippingFee = model.ShippingFee,
                    DiscountAmount = 0,
                    OrderStatus = "pending",
                    Note = model.Note,
                    PaymentMethod = model.PaymentMethod,
                    PaymentStatus = "pending",
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                _unitOfWork.Orders.Add(order);
                _unitOfWork.Save();

                foreach (var item in cart.Items)
                {
                    var orderDetail = new OrderDetail
                    {
                        OrderID = order.OrderID,
                        ProductID = item.ProductId,
                        ProductName = item.ProductName,
                        UnitPrice = item.UnitPrice,
                        Quantity = item.Quantity,
                        SubTotal = item.SubTotal
                    };
                    _unitOfWork.OrderDetails.Add(orderDetail);

                    var product = _unitOfWork.Products.GetById(item.ProductId);
                    if (product != null)
                    {
                        product.Quantity -= item.Quantity;
                        if (product.Quantity < 0) product.Quantity = 0;
                        _unitOfWork.Products.Update(product);
                    }
                }

                _unitOfWork.Save();
                SessionHelper.ClearCart();

                TempData["SuccessMessage"] = "Đặt hàng thành công! Mã đơn hàng: #" + order.OrderCode;
                return RedirectToAction("OrderConfirmation", new { id = order.OrderID });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Đã xảy ra lỗi khi đặt hàng: " + ex.Message);
                return View(model);
            }
        }

        [HttpGet]
        [Authorize]
        public ActionResult OrderConfirmation(int id)
        {
            int userId = CurrentUserId;
            var order = _unitOfWork.Orders.GetById(id);

            if (order == null || order.UserID != userId)
                return HttpNotFound();

            var model = new OrderViewModel
            {
                OrderID = order.OrderID,
                OrderCode = order.OrderCode,
                CustomerName = order.CustomerName,
                CustomerEmail = order.CustomerEmail,
                CustomerPhone = order.CustomerPhone,
                CreatedAt = order.CreatedAt,
                TotalAmount = order.TotalAmount,
                OrderStatus = order.OrderStatus,
                ShippingAddress = order.ShippingAddress,
                Note = order.Note,
                PaymentMethod = order.PaymentMethod,
                PaymentStatus = order.PaymentStatus,
                ShippingFee = order.ShippingFee,
                DiscountAmount = order.DiscountAmount
            };

            return View(model);
        }
    }
}
