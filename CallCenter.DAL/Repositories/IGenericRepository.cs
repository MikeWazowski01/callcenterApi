using CallCenter.Common.Helpers.Response;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Query;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.DAL.Repositories
{
    public interface IGenericRepository<TEntity> where TEntity : class
    {
        IQueryable<TEntity> Query(string sql, params object[] parameters);
        TEntity GetById(long id);
        Task<TEntity> GetByIdAsync(long id);
        TEntity GetData(Expression<Func<TEntity, bool>> predicate = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> include = null,
        bool disableTracking = true);

        TEntity[] GetList(Expression<Func<TEntity, bool>> predicate = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> include = null,
        bool disableTracking = true);

        Task<TEntity[]> GetListAsync(Expression<Func<TEntity, bool>> predicate = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> include = null,
        bool disableTracking = true, CancellationToken cancellationToken = default(CancellationToken));

        Pagination<TEntity[]> GetAllElements(Expression<Func<TEntity, bool>> predicate = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> include = null,
        int page = 0,
        int from = 0,
        int size = Int32.MaxValue,
        bool disableTracking = true);
        Task<TEntity> GetDataAsync(Expression<Func<TEntity, bool>> predicate = null, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null, Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> include = null, bool disableTracking = true, CancellationToken cancellationToken = default);
        Task<Pagination<TEntity[]>> GetAllElementsAsync(Expression<Func<TEntity, bool>> predicate = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> include = null,
        int page = 0,
        int from = 0,
        int size = 20,
        bool disableTracking = true,
         CancellationToken cancellationToken = default(CancellationToken));

        void Add(TEntity entity);
        void Add(TEntity[] data);
        void Delete(long id);
        void Delete(params TEntity[] entities);
        void Update(TEntity entity);
        void Update(params TEntity[] data);

        TEntity Max(Expression<Func<TEntity, bool>> predicate = null, Func<IQueryable<TEntity>,
        IOrderedQueryable<TEntity>> orderBy = null);
        TEntity Min(Expression<Func<TEntity, bool>> predicate = null, Func<IQueryable<TEntity>,
        IOrderedQueryable<TEntity>> orderBy = null);

        Task<List<TEntity>> ExecuteStoredProcedureAsync(string sql, params object[] parameters);

        //Task<int> ExecuteIntAsync(string sql, params object[] parameters);

        long Count(Expression<Func<TEntity, bool>> predicate = null);
        int save();
    }
}
