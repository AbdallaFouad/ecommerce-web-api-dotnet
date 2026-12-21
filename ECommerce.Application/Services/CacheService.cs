using ECommerce.Application.Contracts;
using ECommerce.Domain.Contracts;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace ECommerce.Application.Services
{
    internal class CacheService : ICacheService
    {
        private static readonly JsonSerializerOptions _jsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        private readonly ICacheRepository _cacheRepository;

        public CacheService(ICacheRepository cacheRepository)
        {
            _cacheRepository = cacheRepository;
        }

        public Task<string?> GetAsync(string cacheKey, CancellationToken ct = default)
        {
            return _cacheRepository.GetAsync(cacheKey, ct);
        }

        public async Task SetAsync(string cacheKey, object cacheValue, TimeSpan? ttl = null, CancellationToken ct = default)
        {
            var jsonValue = JsonSerializer.Serialize(cacheValue, _jsonOptions);
            await _cacheRepository.SetAsync(cacheKey, jsonValue, ttl, ct);
        }
    }
}
