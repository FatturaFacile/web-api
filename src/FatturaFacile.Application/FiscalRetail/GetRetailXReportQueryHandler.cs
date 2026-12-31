// <copyright file="GetRetailXReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.PointOfSale;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Computes the X report; it changes nothing.</summary>
/// <param name="sessions">The sessions.</param>
/// <param name="returns">The returns.</param>
/// <param name="figures">The shift data.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The tenant context.</param>
public sealed class GetRetailXReportQueryHandler(
    IRepository<PosSession> sessions,
    IRepository<RetailReturn> returns,
    PosFigures figures,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider) : IRequestHandler<GetRetailXReportQuery, RetailXReportDto>
{
    /// <inheritdoc/>
    public Task<RetailXReportDto> Handle(GetRetailXReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RetailXReportDto> HandleCoreAsync(GetRetailXReportQuery request, CancellationToken cancellationToken)
    {
        var session = await sessions.GetByIdAsync(request.SessionId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PosSession), request.SessionId);
        if (PosSessionStatuses.IsFinal(session.Status))
        {
            throw new BusinessRuleViolationException("pos_x_report_open_only", "The session is closed: read its Z report.");
        }

        var totals = PosFigures.Compute(session, await figures.LoadAsync(session.Id, cancellationToken).ConfigureAwait(false));
        if (string.Equals(session.Status, PosSessionStatuses.ClosingControl, StringComparison.Ordinal))
        {
            totals = totals with { Cash = totals.Cash with { ExpectedClosingCash = null } };
        }

        var given = await returns.ListAsync(r => r.PosSessionId == session.Id, cancellationToken).ConfigureAwait(false);
        var gross = given.Sum(r => r.TotalGross);
        var zone = await CorrispettiviZone.OfAsync(tenants, tenantProvider, cancellationToken).ConfigureAwait(false);
        return new RetailXReportDto(
            "x",
            session.Id,
            RetailBusinessDay.Of(session, zone),
            totals,
            given.Count,
            gross,
            totals.GrossTotal - gross);
    }
}
