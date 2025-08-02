using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.IdentityModel.Tokens;
using PlanIt.Application.Exceptions;
using PlanIt.Application.IRepositories;
using PlanIt.Application.Models;
using PlanIt.Persistence.DataBaseContext;
using System.Linq.Expressions;

namespace PlanIt.Persistence.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly IMapper _mapper;
        private readonly PlanItDBContext _context;
        private DbSet<T> _table;
        public GenericRepository(PlanItDBContext context, IMapper mapper)
        {
            _context = context;
            _table = _context.Set<T>();
            _mapper = mapper;
        }

        public async Task<TResult> AddAsync<TSource, TResult>(TSource source)
        {
            var entity = _mapper.Map<T>(source);
            await _context.AddAsync(entity);
            await _context.SaveChangesAsync();
            return _mapper.Map<TResult>(entity);
        }

        public async Task<T> AddAsync(T entity)
        {
            await _context.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task DeleteAsync(T entity)
        {
            _context.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string id)
        {
            var entity = await _table.FindAsync(id);
            if (entity == null)
                throw new NotFoundException(typeof(T).Name, !id.IsNullOrEmpty() ? id : "No KEY provided");
            _context.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteRangeAsync(List<T> range)
        {
            _context.RemoveRange(range);
            await _context.SaveChangesAsync();
        }

        public virtual async Task<TResult> GetAsync<TResult>(string id)
        {
            var result = await _table.FindAsync(id);
            if (result == null)
                throw new NotFoundException(typeof(T).Name, !id.IsNullOrEmpty() ? id : "No KEY provided");
            return _mapper.Map<TResult>(result);
        }

        public async Task<TResult> GetAsync<TResult>(Expression<Func<T, bool>> expression)
        {
            IQueryable<T> query = _table;
            var entity = await query.AsNoTracking().SingleOrDefaultAsync(expression);
            if (entity == null)
                throw new NotFoundException(typeof(T).Name, "");
            return _mapper.Map<TResult>(entity);
        }

        public async Task<List<TResult>> GetListAsync<TResult>(Expression<Func<T, bool>> expression = null)
        {
            IQueryable<T> query = _table;
            List<TResult> result = new();
            //returns all entities if expression is null
            if (expression != null)
                query = query.AsNoTracking().Where(expression);
            result = await query.AsNoTracking().ProjectTo<TResult>(_mapper.ConfigurationProvider).ToListAsync();
            return result;
        }

        public async Task<List<T>> GetListAsync(Expression<Func<T, bool>> expression = null)
        {
            IQueryable<T> query = _table;
            List<T> result = new();
            //returns all entities if expression is null
            if (expression != null)
                query = query.AsNoTracking().Where(expression);
            return await query.AsNoTracking().ToListAsync();
        }

        public async Task<PagedResult<TResult>> GetListAsync<TResult>(QueryParameters queryParams, Expression<Func<T, bool>> expression = null)
        {
            IQueryable<T> query = _table;
            List<TResult> items = new();

            int pagesCount = (int)Math.Ceiling((double)query.Count() / queryParams.PageSize);

            //returns all entities if expression is null
            if (expression != null)
                query = query.AsNoTracking().Where(expression);
            items = await query.AsNoTracking().Skip((queryParams.PageNumber - 1) * queryParams.PageSize).Take(queryParams.PageSize).ProjectTo<TResult>(_mapper.ConfigurationProvider).ToListAsync();
            var result = new PagedResult<TResult>()
            {
                Items = items,
                PageNumber = queryParams.PageNumber,
                RecordNumber = items.Count,
                TotalCount = items.Count,
            };
            return result;
        }

        public async Task UpdateAsync(T entity)
        {
            _context.Update(entity);
            await _context.SaveChangesAsync();
        }

    }
}
