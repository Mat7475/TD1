using System.Collections.Generic;
using System.Threading.Tasks;

namespace TD1Front.Service.Interface
{
    public interface IWebService<T>
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        Task<T> CreateAsync(T entity);
        Task UpdateAsync(int id, T entity);
        Task DeleteAsync(int id);
        Task<IEnumerable<T>> GetWithParamsAsync(Dictionary<string, string?> parameters);
    }
}
