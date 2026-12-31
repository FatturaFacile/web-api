// <copyright file="GetCorrispettiviRegisterQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Handles <see cref="GetCorrispettiviRegisterQuery"/>.</summary>
/// <param name="aggregator">The aggregator.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The active tenant.</param>
public sealed class GetCorrispettiviRegisterQueryHandler(
    CorrispettiviAggregator aggregator,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider) : IRequestHandler<GetCorrispettiviRegisterQuery, CorrispettiviRegisterDto>
{
    /// <inheritdoc/>
    public Task<CorrispettiviRegisterDto> Handle(GetCorrispettiviRegisterQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CorrispettiviRegisterDto> HandleCoreAsync(GetCorrispettiviRegisterQuery request, CancellationToken cancellationToken)
    {
        var from = new DateOnly(request.Year!.Value, request.Month!.Value, 1);
        var rows = await aggregator.BetweenAsync(from, from.AddMonths(1).AddDays(-1), cancellationToken).ConfigureAwait(false);
        var zone = await CorrispettiviZone.OfAsync(tenants, tenantProvider, cancellationToken).ConfigureAwait(false);
        var totals = new CorrispettiviTotalsDto(rows.Sum(r => r.TotalNet), rows.Sum(r => r.TotalTax), rows.Sum(r => r.TotalGross));
        return new CorrispettiviRegisterDto(from.Year, from.Month, zone.Id, rows, totals);
    }
}
