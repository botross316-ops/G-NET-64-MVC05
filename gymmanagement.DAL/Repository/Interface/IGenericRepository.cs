using gymmanagement.DAL.Date.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace gymmanagement.DAL.Repository.Interface
{
    public interface IGenericRepository<TEntity> where TEntity : Base_Entity, new()
    {

        Task<TEntity?> GetByIdAsync(int Id, CancellationToken ct= default);
        Task<IEnumerable<TEntity>> GetAllyAsync(bool tracking = false, CancellationToken ct = default);
         
        Task<int> AddAsync(TEntity entity, CancellationToken ct = default);
        Task<int> UpdateAsync(TEntity entity, CancellationToken ct = default);
        Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default);
        Task<bool> AnyAsyvc(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);

        Task<TEntity> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate ,bool tracking =false, CancellationToken ct = default);
    }
}
