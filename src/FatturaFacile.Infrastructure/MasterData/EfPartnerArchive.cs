// <copyright file="EfPartnerArchive.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MasterData;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.MasterData;

/// <summary>Reads partners of the current tenant, archived ones included.</summary>
/// <param name="context">The database.</param>
public sealed class EfPartnerArchive(ApplicationDbContext context) : IPartnerArchive
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<Contact>> ListAsync(IReadOnlyList<Guid> ids, CancellationToken cancellationToken) =>
        await context.Contacts.IgnoreQueryFilters([QueryFilterNames.SoftDelete])
            .Where(c => ids.Contains(c.Id))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
}
