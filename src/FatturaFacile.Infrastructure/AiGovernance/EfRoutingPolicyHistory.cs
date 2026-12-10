// <copyright file="EfRoutingPolicyHistory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiGovernance.Routing;
using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.AiGovernance;

/// <summary>
/// Reads whether the current company ever had a routing rule, deleted ones included (the tenant filter stays on).
/// </summary>
/// <param name="context">The context.</param>
public sealed class EfRoutingPolicyHistory(ApplicationDbContext context) : IRoutingPolicyHistory
{
    /// <inheritdoc/>
    public Task<bool> AnyEverAsync(CancellationToken cancellationToken) =>
        context.Set<TenantLlmRoutingPolicy>().IgnoreQueryFilters([QueryFilterNames.SoftDelete]).AnyAsync(cancellationToken);
}
