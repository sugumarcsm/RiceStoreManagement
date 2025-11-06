using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace RiceStoreManagement.API.Mappings.Extensions
{
    /// <summary>
    /// Provides IQueryable projection helpers for EF Core queries.
    /// Improves performance by projecting directly in SQL.
    /// </summary>
    public static class ProjectionExtensions
    {
        public static IQueryable<TDestination> ProjectToDto<TDestination>(
            this IQueryable source,
            IMapper mapper)
        {
            return source.ProjectTo<TDestination>(mapper.ConfigurationProvider);
        }

        public static async Task<List<TDestination>> ToDtoListAsync<TDestination>(
            this IQueryable source,
            IMapper mapper,
            CancellationToken cancellationToken = default)
        {
            return await source.ProjectTo<TDestination>(mapper.ConfigurationProvider).ToListAsync(cancellationToken);
        }
    }
}
