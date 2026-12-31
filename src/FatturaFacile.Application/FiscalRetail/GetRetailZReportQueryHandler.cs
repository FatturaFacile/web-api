// <copyright file="GetRetailZReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.PointOfSale;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Reads the sealed report and compares the takings with the fiscal documents.</summary>
/// <param name="sessions">The sessions.</param>
/// <param name="reports">The reports.</param>
/// <param name="orders">The sales.</param>
/// <param name="returns">The returns.</param>
/// <param name="documents">The commercial documents.</param>
/// <param name="days">The daily takings.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The tenant context.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The sources of the reconciliation, injected.")]
public sealed class GetRetailZReportQueryHandler(
    IRepository<PosSession> sessions,
    IRepository<PosZReport> reports,
    IRepository<PosOrder> orders,
    IRepository<RetailReturn> returns,
    IRepository<CommercialDocument> documents,
    IRepository<DailyCorrispettivo> days,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider) : IRequestHandler<GetRetailZReportQuery, RetailZReportDto>
{
    /// <inheritdoc/>
    public Task<RetailZReportDto> Handle(GetRetailZReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RetailZReportDto> HandleCoreAsync(GetRetailZReportQuery request, CancellationToken cancellationToken)
    {
        var session = await sessions.GetByIdAsync(request.SessionId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PosSession), request.SessionId);
        if (!PosSessionStatuses.IsFinal(session.Status))
        {
            throw new BusinessRuleViolationException("pos_z_report_closed_only", "The session is still open: read its X report.");
        }

        var found = await reports.ListAsync(r => r.PosSessionId == session.Id, cancellationToken).ConfigureAwait(false);
        var report = found.Count > 0 ? found[0] : throw EntityNotFoundException.For(nameof(PosZReport), session.Id);
        var given = await returns.ListAsync(r => r.PosSessionId == session.Id, cancellationToken).ConfigureAwait(false);
        var zone = await CorrispettiviZone.OfAsync(tenants, tenantProvider, cancellationToken).ConfigureAwait(false);
        var date = RetailBusinessDay.Of(session, zone);
        return new RetailZReportDto(
            "z",
            date,
            PosZReportRows.From(report),
            given.Count,
            given.Sum(r => r.TotalGross),
            await ReconcileAsync(session.Id, date, given.Sum(r => r.TotalGross), cancellationToken).ConfigureAwait(false));
    }

    private async Task<RetailReconciliationDto> ReconcileAsync(Guid sessionId, DateOnly date, decimal returned, CancellationToken cancellationToken)
    {
        var sold = await orders.ListAsync(
            o => o.PosSessionId == sessionId && (o.Status == PosOrderStatuses.Paid || o.Status == PosOrderStatuses.Invoiced),
            cancellationToken).ConfigureAwait(false);
        var saleIds = sold.Select(o => (Guid?)o.Id).ToArray();
        var issued = await documents.ListAsync(d => saleIds.Contains(d.PosSaleId) && d.DocumentType == CommercialDocument.SaleType, cancellationToken).ConfigureAwait(false);
        var issuedIds = issued.Select(d => (Guid?)d.Id).ToArray();
        var corrections = await documents.ListAsync(d => issuedIds.Contains(d.RelatedDocumentId), cancellationToken).ConfigureAwait(false);
        var documented = issued.Sum(d => d.TotalGross) - corrections.Sum(d => d.TotalGross);
        var rows = await days.ListAsync(d => d.BusinessDate == date, cancellationToken).ConfigureAwait(false);
        return new RetailReconciliationDto(
            documented,
            sold.Sum(o => o.TotalGross) - returned - documented,
            issued.Count,
            rows.Count > 0,
            rows.Sum(r => r.TotalGross),
            [.. rows.Select(r => r.GatewayStatus).Distinct(StringComparer.Ordinal)]);
    }
}
