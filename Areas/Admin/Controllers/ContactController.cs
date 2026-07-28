using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Badminton.Filters;
using Web_Badminton.Repositories;
using Web_Badminton.ViewModels;

namespace Web_Badminton.Areas.Admin.Controllers
{
    [AdminAuthorizationFilter]
    public class ContactController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public ContactController()
        {
            _unitOfWork = new UnitOfWork();
        }

        public ActionResult Index(string keyword, int page = 1)
        {
            int pageSize = 10;
            var query = _unitOfWork.Contacts.Query();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(c => c.FullName.Contains(keyword) ||
                    c.Email.Contains(keyword) ||
                    c.Subject.Contains(keyword));
            }

            int totalItems = query.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);
            page = Math.Max(1, Math.Min(page, totalPages > 0 ? totalPages : 1));

            var contacts = query.OrderByDescending(c => c.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var model = new AdminContactListViewModel
            {
                Contacts = contacts.Select(c => new AdminContactViewModel
                {
                    ContactID = c.ContactID,
                    FullName = c.FullName,
                    Email = c.Email,
                    Phone = c.Phone,
                    Subject = c.Subject,
                    MessageContent = c.MessageContent,
                    IPAddress = c.IPAddress,
                    UserAgent = c.UserAgent,
                    CreatedAt = c.CreatedAt
                }).ToList(),
                SearchKeyword = keyword,
                Pagination = new PaginationViewModel
                {
                    CurrentPage = page,
                    TotalPages = totalPages,
                    TotalItems = totalItems,
                    PageSize = pageSize,
                    Action = "Index",
                    Controller = "Contact",
                    Area = "Admin"
                }
            };

            return View(model);
        }

        public ActionResult Details(int id)
        {
            var contact = _unitOfWork.Contacts.GetById(id);
            if (contact == null) return HttpNotFound();

            var model = new AdminContactViewModel
            {
                ContactID = contact.ContactID,
                FullName = contact.FullName,
                Email = contact.Email,
                Phone = contact.Phone,
                Subject = contact.Subject,
                MessageContent = contact.MessageContent,
                IPAddress = contact.IPAddress,
                UserAgent = contact.UserAgent,
                CreatedAt = contact.CreatedAt
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var contact = _unitOfWork.Contacts.GetById(id);
            if (contact == null) return HttpNotFound();

            _unitOfWork.Contacts.Delete(contact);
            _unitOfWork.Save();

            TempData["Success"] = "Đã xóa liên hệ.";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _unitOfWork.Dispose();
            base.Dispose(disposing);
        }
    }
}
