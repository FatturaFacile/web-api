// <copyright file="EfPassiveInvoiceHashLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Purchases.PassiveInvoices;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Purchases;

/// <summary>
/// <see cref="IPassiveInvoiceHashLookup"/> over "passive_invoices": the soft-delete filter is bypassed (the tenant filter
/// stays), because a deleted document still holds its hash in the unique index.
/// </summary>
/// <param name="context">The context.</param>
public sealed class EfPassiveInvoiceHashLookup(ApplicationDbContext context) : IPassiveInvoiceHashLookup
{
    /// <inheritdoc/>
    public Task<PassiveInvoice?> FindAsync(string documentHash, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(documentHash);
        return context.PassiveInvoices
            .IgnoreQueryFilters([QueryFilterNames.SoftDelete])
            .FirstOrDefaultAsync(i => i.DocumentHash == documentHash, cancellationToken);
    }
}
