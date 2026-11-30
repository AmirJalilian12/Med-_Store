
using Mapster;

namespace Application.Common.Mapping;

public interface IMapFrom<T>
{
     void Mapping(TypeAdapterConfig config)
    {
        config.NewConfig(typeof(T), GetType());
    }
}
