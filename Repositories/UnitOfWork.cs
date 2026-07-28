using Web_Badminton.Data;
using Web_Badminton.Models;

namespace Web_Badminton.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IRepository<Category> _categories;
        private IRepository<Brand> _brands;
        private IRepository<Product> _products;
        private IRepository<ProductImage> _productImages;
        private IRepository<User> _users;
        private IRepository<Order> _orders;
        private IRepository<OrderDetail> _orderDetails;
        private IRepository<Contact> _contacts;
        private IRepository<Post> _posts;
        private IRepository<GuideContent> _guideContents;
        private IRepository<GuideCategory> _guideCategories;
        private IRepository<Setting> _settings;

        public UnitOfWork()
        {
            _context = new ApplicationDbContext();
        }

        public IRepository<Category> Categories => _categories ?? (_categories = new Repository<Category>(_context));
        public IRepository<Brand> Brands => _brands ?? (_brands = new Repository<Brand>(_context));
        public IRepository<Product> Products => _products ?? (_products = new Repository<Product>(_context));
        public IRepository<ProductImage> ProductImages => _productImages ?? (_productImages = new Repository<ProductImage>(_context));
        public IRepository<User> Users => _users ?? (_users = new Repository<User>(_context));
        public IRepository<Order> Orders => _orders ?? (_orders = new Repository<Order>(_context));
        public IRepository<OrderDetail> OrderDetails => _orderDetails ?? (_orderDetails = new Repository<OrderDetail>(_context));
        public IRepository<Contact> Contacts => _contacts ?? (_contacts = new Repository<Contact>(_context));
        public IRepository<Post> Posts => _posts ?? (_posts = new Repository<Post>(_context));
        public IRepository<GuideContent> GuideContents => _guideContents ?? (_guideContents = new Repository<GuideContent>(_context));
        public IRepository<GuideCategory> GuideCategories => _guideCategories ?? (_guideCategories = new Repository<GuideCategory>(_context));
        public IRepository<Setting> Settings => _settings ?? (_settings = new Repository<Setting>(_context));

        public void Save()
        {
            _context.SaveChanges();
        }

        private bool _disposed = false;

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _context.Dispose();
                }
            }
            _disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            System.GC.SuppressFinalize(this);
        }
    }
}
