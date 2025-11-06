using AutoMapper;

namespace RiceStoreManagement.API.Mappings.Base
{
    /// <summary>
    /// Serves as a base mapping profile for global conventions or shared mappings.
    /// This keeps consistent mapping behavior across the entire domain layer.
    /// </summary>
    public sealed class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // 🔹 Global mapping conventions
            ShouldMapProperty = p => p.GetMethod.IsPublic || p.GetMethod.IsAssembly;
            AllowNullCollections = true;
        }
    }
}
