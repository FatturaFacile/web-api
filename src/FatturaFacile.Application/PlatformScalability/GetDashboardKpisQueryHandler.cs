// <copyright file="GetDashboardKpisQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Computes the figures of the tenant.</summary>
/// <param name="contacts">The contacts.</param>
/// <param name="products">The products.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="executor">The executor.</param>
/// <param name="time">The time.</param>
public sealed class GetDashboardKpisQueryHandler(IRepository<Contact> contacts, IRepository<CatalogProduct> products, IRepository<Invoice> invoices, ITenantProvider tenants, IQueryExecutor executor, TimeProvider time)
    : IRequestHandler<GetDashboardKpisQuery, DashboardKpisDto>
{
    /// <inheritdoc/>
    public Task<DashboardKpisDto> Handle(GetDashboardKpisQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<DashboardKpisDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var tenant = tenants.TenantId;
        var now = time.GetUtcNow();
        var since = DateOnly.FromDateTime(now.UtcDateTime.AddMonths(-12));
        var totals = await executor.ToListAsync(invoices.Query().Where(i => i.Date >= since).Select(i => i.TotalGross), cancellationToken).ConfigureAwait(false);
        return new DashboardKpisDto(
            await executor.CountAsync(contacts.Query(), cancellationToken).ConfigureAwait(false),
            await executor.CountAsync(products.Query().Where(p => p.TenantId == tenant), cancellationToken).ConfigureAwait(false),
            await executor.CountAsync(invoices.Query(), cancellationToken).ConfigureAwait(false),
            totals.Sum().ToString("0.00", CultureInfo.InvariantCulture),
            now);
    }
}
