// <copyright file="PlanLimitsResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Resolves the limits of the active tenant from its plan code.</summary>
/// <param name="tenants">The tenants.</param>
/// <param name="current">The active tenant.</param>
/// <param name="options">The settings.</param>
public sealed class PlanLimitsResolver(IRepository<Tenant> tenants, ITenantProvider current, IOptions<PlatformScaleOptions> options)
{
    /// <summary>Gets the limits of the active tenant.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The limits.</returns>
    public async Task<PlanLimits> ResolveAsync(CancellationToken cancellationToken)
    {
        var tenant = await tenants.GetByIdAsync(current.TenantId ?? Guid.Empty, cancellationToken).ConfigureAwait(false);
        var code = string.IsNullOrWhiteSpace(tenant?.PlanCode) ? "default" : tenant.PlanCode.ToLowerInvariant();
        var plan = options.Value.Plans.TryGetValue(code, out var own) ? own : options.Value.Plans["default"];
        return new PlanLimits
        {
            PlanCode = code,
            ApiRequestsPerMinute = plan.ApiRequestsPerMinute,
            ApiRequestsPerUserPerMinute = plan.ApiRequestsPerUserPerMinute,
            ConcurrentHeavyJobs = Math.Max(1, plan.ConcurrentHeavyJobs),
            MaxBatchRows = plan.MaxBatchRows,
            MaxPayloadKb = plan.MaxPayloadKb,
            MaxExportRows = plan.MaxExportRows,
        };
    }
}
