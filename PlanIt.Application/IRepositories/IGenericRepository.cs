using Microsoft.EntityFrameworkCore.Query;
using PlanIt.Application.Models;
using System.Linq.Expressions;
namespace PlanIt.Application.IRepositories
{
    public interface IGenericRepository<T> where T : class
    {
        Task<TResult> GetAsync<TResult>(string id);
        Task<TResult> GetAsync<TResult>(Expression<Func<T,bool>> expression);
        Task<List<TResult>> GetListAsync<TResult>(Expression<Func<T, bool>> expression = null);
        Task<List<T>> GetListAsync(Expression<Func<T, bool>> expression = null);
        Task<PagedResult<TResult>> GetListAsync<TResult>(QueryParameters queryParams, Expression<Func<T, bool>> expression = null);
        Task<TResult> AddAsync<TSource,TResult>(TSource source);
        Task<T> AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(T entity);
        Task DeleteAsync(string id);
        Task DeleteRangeAsync(List<T> range);
    }
}
