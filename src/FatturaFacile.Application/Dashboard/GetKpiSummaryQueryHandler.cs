// <copyright file="GetKpiSummaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Dashboard;

/// <summary>
/// Handles <see cref="GetKpiSummaryQuery"/>. Partially paid invoices add their residual to the receivables and what was
/// collected to the revenue; paid invoices count with their gross, as some are marked paid without a recorded payment.
/// </summary>
/// <param name="tenants">The tenant repository.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="invoices">The sales invoices.</param>
/// <param name="executor">Runs the queries.</param>
/// <param name="clock">The clock.</param>
public sealed class GetKpiSummaryQueryHandler(
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    IRepository<Invoice> invoices,
    IQueryExecutor executor,
    IDateTimeProvider clock) : IRequestHandler<GetKpiSummaryQuery, KpiSummaryDto>
{
    /// <inheritdoc/>
    public Task<KpiSummaryDto> Handle(GetKpiSummaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<KpiSummaryDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var id = tenantProvider.TenantId ?? Guid.Empty;
        var tenant = await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Tenant), id);
        var rows = await executor
            .ToListAsync(invoices.Query().Select(i => new { i.PaymentStatus, i.TotalGross, i.TotalPaid }), cancellationToken)
            .ConfigureAwait(false);

        var revenue = 0m;
        var unpaid = 0m;
        foreach (var row in rows)
        {
            if (string.Equals(row.PaymentStatus, InvoiceStatuses.Paid, StringComparison.Ordinal))
            {
                revenue += row.TotalGross;
                continue;
            }

            var partial = string.Equals(row.PaymentStatus, InvoiceStatuses.PartiallyPaid, StringComparison.Ordinal);
            if (partial)
            {
                revenue += row.TotalPaid;
            }

            if ((partial || string.Equals(row.PaymentStatus, InvoiceStatuses.Unpaid, StringComparison.Ordinal)) && row.TotalGross > row.TotalPaid)
            {
                unpaid += row.TotalGross - row.TotalPaid;
            }
        }

        var currency = tenant.DefaultCurrency;
        return new KpiSummaryDto(
            new KpiSummaryTenantDto(tenant.Id, tenant.Name, tenant.Country, currency),
            new KpiSummaryFiguresDto(
                Math.Round(revenue, 2, MidpointRounding.AwayFromZero),
                Math.Round(unpaid, 2, MidpointRounding.AwayFromZero),
                rows.Count,
                currency),
            clock.UtcNow);
    }
}
