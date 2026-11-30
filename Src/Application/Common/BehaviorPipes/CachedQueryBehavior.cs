using Application.Contracts;
using Application.Helper;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;

namespace Application.Common.BehaviorPipes;

public class CachedQueryBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : ICacheQuery, IRequest<TResponse>
{
    private readonly IDistributedCache _cache;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CachedQueryBehavior(
        IDistributedCache cache,
        IHttpContextAccessor httpContextAccessor)
    {
        _cache = cache;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var httpRequest = _httpContextAccessor.HttpContext?.Request;

        if (httpRequest is null ||
            !HttpMethods.IsGet(httpRequest.Method) ||
            request.HoursSaveData <= 0)
        {
            return await next();
        }

        var key = $"{typeof(TRequest).FullName}:" +
                  IdGenerator.GenerateCachekeyFromRequest(httpRequest);

        var cachedJson = await _cache.GetStringAsync(key, cancellationToken);

        if (cachedJson is not null)
        {
            var cachedResponse = JsonConvert.DeserializeObject<TResponse>(cachedJson);

            if (cachedResponse is not null)
                return cachedResponse;
        }

        var response = await next();

        if (response is not null)
        {
            await _cache.SetStringAsync(
                key,
                JsonConvert.SerializeObject(response),
                new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow =
                        TimeSpan.FromHours(request.HoursSaveData)
                },
                cancellationToken);
        }

        return response;
    }
}
