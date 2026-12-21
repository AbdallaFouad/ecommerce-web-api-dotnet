using ECommerce.Application.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text;

namespace ECommerce.API.Attributes
{
    public class RedisCacheAttribute : ActionFilterAttribute
    {
        private readonly int _durationInSeconds;

        public RedisCacheAttribute(int durationInSeconds = 60)
        {
            _durationInSeconds = durationInSeconds;
        }

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var services = context.HttpContext.RequestServices;
            var logger = services.GetRequiredService<ILogger<RedisCacheAttribute>>();
            var cacheKey = CreateCacheKey(context.HttpContext.Request);

            // If Redis is down, skip the cache and run the action normally.
            ICacheService? cacheService = null;
            try
            {
                cacheService = services.GetRequiredService<ICacheService>();
                var data = await cacheService.GetAsync(cacheKey);
                if (!string.IsNullOrWhiteSpace(data))
                {
                    context.Result = new ContentResult
                    {
                        Content = data,
                        ContentType = "application/json",
                        StatusCode = 200
                    };
                    return;
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Cache read failed for {CacheKey}", cacheKey);
                cacheService = null;
            }

            var executedContext = await next.Invoke();
            if (cacheService is not null && executedContext.Result is OkObjectResult { Value: not null } ok)
            {
                try
                {
                    await cacheService.SetAsync(cacheKey, ok.Value, TimeSpan.FromSeconds(_durationInSeconds));
                }
                catch (Exception ex)
                {
                    logger.LogWarning(ex, "Cache write failed for {CacheKey}", cacheKey);
                }
            }
        }

        private string CreateCacheKey(HttpRequest request)
        {
            var key = new StringBuilder();
            key.Append(request.Path);

            if (request.Query.Any())
            {
                key.Append("?");
                foreach(var (k, v) in request.Query.OrderBy(kvp => kvp.Key))
                {
                    key.Append(k).Append("=").Append(v).Append("&");
                }   
            }

            return key.ToString();
        }
    }
}
