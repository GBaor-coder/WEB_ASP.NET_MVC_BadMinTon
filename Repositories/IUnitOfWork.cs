using Web_Badminton.Data;
using Web_Badminton.Models;

namespace Web_Badminton.Repositories
{
    public interface IUnitOfWork : System.IDisposable
    {
        IRepository<Category> Categories { get; }
        IRepository<Brand> Brands { get; }
        IRepository<Product> Products { get; }
        IRepository<ProductImage> ProductImages { get; }
        IRepository<User> Users { get; }
        IRepository<Order> Orders { get; }
        IRepository<OrderDetail> OrderDetails { get; }
        IRepository<Contact> Contacts { get; }
        IRepository<Post> Posts { get; }
        IRepository<GuideContent> GuideContents { get; }
        IRepository<GuideCategory> GuideCategories { get; }
        IRepository<Setting> Settings { get; }
        void Save();
    }
}
