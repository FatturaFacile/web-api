// <copyright file="ApiKeyRateLimiter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Threading.RateLimiting;
using FatturaFacile.Application.Integrations;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Api.Integrations;

/// <summary>
/// Limits the requests of one key and of all the keys of a tenant together, so that more keys do not multiply the quota
/// (fixed one-minute windows, per instance).
/// </summary>
public sealed class ApiKeyRateLimiter : IDisposable
{
    private const int WindowSeconds = 60;

    private readonly int _keyLimit;
    private readonly int _tenantLimit;
    private readonly PartitionedRateLimiter<Guid> _keys;
    private readonly PartitionedRateLimiter<Guid> _tenants;

    /// <summary>Initializes a new instance of the <see cref="ApiKeyRateLimiter"/> class.</summary>
    /// <param name="options">The limits.</param>
    public ApiKeyRateLimiter(IOptions<ApiKeyOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        _keyLimit = Math.Max(1, options.Value.RateLimitPerMinute);
        _tenantLimit = Math.Max(1, options.Value.TenantRateLimitPerMinute);
        _keys = Create(_keyLimit);
        _tenants = Create(_tenantLimit);
    }

    /// <summary>Takes one request from both quotas.</summary>
    /// <param name="keyId">The key.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <returns>The decision.</returns>
    public ApiKeyRateDecision Acquire(Guid keyId, Guid tenantId)
    {
        using var key = _keys.AttemptAcquire(keyId);
        if (!key.IsAcquired)
        {
            return Refused(key, _keyLimit);
        }

        using var tenant = _tenants.AttemptAcquire(tenantId);
        return tenant.IsAcquired
            ? new ApiKeyRateDecision(IsAllowed: true, _keyLimit, _keys.GetStatistics(keyId)?.CurrentAvailablePermits ?? 0, RetryAfterSeconds: 0)
            : Refused(tenant, _tenantLimit);
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        _keys.Dispose();
        _tenants.Dispose();
    }

    private static ApiKeyRateDecision Refused(RateLimitLease lease, int limit) =>
        new(IsAllowed: false, limit, Remaining: 0, lease.TryGetMetadata(MetadataName.RetryAfter, out var after) ? (int)Math.Ceiling(after.TotalSeconds) : WindowSeconds);

    private static PartitionedRateLimiter<Guid> Create(int limit) =>
        PartitionedRateLimiter.Create<Guid, Guid>(id => RateLimitPartition.GetFixedWindowLimiter(id, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = limit,
            Window = TimeSpan.FromSeconds(WindowSeconds),
            QueueLimit = 0,
        }));
}
