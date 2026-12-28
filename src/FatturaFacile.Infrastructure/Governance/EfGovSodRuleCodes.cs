// <copyright file="EfGovSodRuleCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Governance;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Governance;

/// <summary>Reads the rule codes of the active company, lifting only the soft-delete filter.</summary>
/// <param name="context">The context.</param>
public sealed class EfGovSodRuleCodes(ApplicationDbContext context) : IGovSodRuleCodes
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<string>> ListAsync(CancellationToken cancellationToken) =>
        await context.Set<GovSodRule>()
            .IgnoreQueryFilters([QueryFilterNames.SoftDelete])
            .Select(r => r.Code)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
}
