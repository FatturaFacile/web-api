// <copyright file="EfEbillWebhookDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissEbill.Webhooks;
using FatturaFacile.Domain.SwissEbill;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.SwissEbill;

/// <summary>
/// <see cref="IEbillWebhookDirectory"/> over the issuer table. Only the tenant filter is lifted, on purpose, and only
/// for an exact match of the unique, unguessable slug.
/// </summary>
/// <param name="context">The database context.</param>
public sealed class EfEbillWebhookDirectory(ApplicationDbContext context) : IEbillWebhookDirectory
{
    /// <inheritdoc/>
    public Task<EbillSetting?> FindBySlugAsync(string slug, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(slug);
        return context.Set<EbillSetting>()
            .IgnoreQueryFilters([QueryFilterNames.Tenant])
            .AsNoTracking()
            .SingleOrDefaultAsync(s => s.WebhookSlug == slug, cancellationToken);
    }
}
