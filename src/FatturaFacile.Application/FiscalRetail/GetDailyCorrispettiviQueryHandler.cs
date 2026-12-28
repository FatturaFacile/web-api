// <copyright file="GetDailyCorrispettiviQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Handles <see cref="GetDailyCorrispettiviQuery"/>.</summary>
/// <param name="days">The daily rows.</param>
/// <param name="aggregator">The aggregator.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetDailyCorrispettiviQueryHandler(
    IRepository<DailyCorrispettivo> days,
    CorrispettiviAggregator aggregator,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    IMapper mapper) : IRequestHandler<GetDailyCorrispettiviQuery, DailyCorrispettiviDto>
{
    /// <inheritdoc/>
    public Task<DailyCorrispettiviDto> Handle(GetDailyCorrispettiviQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DailyCorrispettiviDto> HandleCoreAsync(GetDailyCorrispettiviQuery request, CancellationToken cancellationToken)
    {
        var day = DateOnly.ParseExact(request.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var closed = await days.ListAsync(d => d.BusinessDate == day, cancellationToken).ConfigureAwait(false);
        var rows = closed.Count > 0
            ? closed.OrderBy(d => d.TaxRate).ThenBy(d => d.VatNature, StringComparer.Ordinal).Select(mapper.Map<CorrispettiviRowDto>).ToList()
            : await aggregator.BetweenAsync(day, day, cancellationToken).ConfigureAwait(false);
        var zone = await CorrispettiviZone.OfAsync(tenants, tenantProvider, cancellationToken).ConfigureAwait(false);
        return new DailyCorrispettiviDto(day, zone.Id, closed.Count > 0, rows);
    }
}
