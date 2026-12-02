using gymmanagement.DAL.Date.DbcontextS;
using gymmanagement.DAL.Date.Models;
using gymmanagement.DAL.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace gymmanagement.DAL.Repository.Class
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : Base_Entity, new()
    {
        private readonly Dbcontext_gym _DbContext;
        private readonly DbSet<TEntity> _Set;
        public GenericRepository(Dbcontext_gym Dbcontext_Gym)
        {
            _DbContext = Dbcontext_Gym;
            _Set= _DbContext.Set<TEntity>();
        }
        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            _Set.Add(entity);

            return  await  _DbContext.SaveChangesAsync();
        }

        public Task<bool> AnyAsyvc(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        {
           return _Set.AsNoTracking().AnyAsync(predicate, ct);
        }

        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
             _Set.Remove(entity);
            return await _DbContext.SaveChangesAsync();
        }

        public async Task<TEntity> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
             IQueryable<TEntity> query= tracking ? _Set : _Set.AsNoTracking();
            return await query.FirstOrDefaultAsync(predicate);
        }

        public async Task<IEnumerable<TEntity>> GetAllyAsync(bool tracking = false, CancellationToken ct = default)
        {
             IQueryable<TEntity> query =tracking ?_Set : _Set.AsNoTracking();

            return await query.ToListAsync();
        }

        public async Task<TEntity?> GetByIdAsync(int Id, CancellationToken ct = default)
        {
            return await _Set.FindAsync(Id, ct);
        }

        public async Task<int> UpdateAsync(TEntity entity, CancellationToken ct = default)
        {
            _Set.Update(entity);
            return await _DbContext.SaveChangesAsync();
        }
    }
}
