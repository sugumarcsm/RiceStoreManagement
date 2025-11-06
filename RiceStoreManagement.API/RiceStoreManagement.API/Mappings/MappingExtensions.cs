using AutoMapper;

namespace RiceStoreManagement.API.Mappings.Extensions
{
    /// <summary>
    /// Provides short-hand extension methods for object-to-object mapping.
    /// Reduces boilerplate across services and controllers.
    /// </summary>
    public static class MappingExtensions
    {
        public static TDestination MapTo<TDestination>(this object source, IMapper mapper)
            => mapper.Map<TDestination>(source);

        public static TDestination MapTo<TSource, TDestination>(this TSource source, IMapper mapper)
            => mapper.Map<TSource, TDestination>(source);
    }
}
