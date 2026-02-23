using ECom_API.Models;
using ECom_API.Repositories;

namespace ECom_API.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Product> Products { get; }
        Task<int> CompleteAsync();
    }
}
