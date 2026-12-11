// <copyright file="GetRevenueContractQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Revenue;

/// <summary>
/// Handles <see cref="GetRevenueContractQuery"/> (Laravel "RevenueRecognitionController::showContract").
/// </summary>
/// <param name="contracts">The revenue contracts.</param>
/// <param name="obligations">The performance obligations.</param>
/// <param name="slices">The revenue slices.</param>
public sealed class GetRevenueContractQueryHandler(
    IRepository<RevenueContract> contracts,
    IRepository<PerformanceObligation> obligations,
    IRepository<RevenueSchedule> slices) : IRequestHandler<GetRevenueContractQuery, RevenueContractDto>
{
    /// <inheritdoc/>
    public Task<RevenueContractDto> Handle(GetRevenueContractQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RevenueContractDto> HandleCoreAsync(GetRevenueContractQuery request, CancellationToken cancellationToken)
    {
        var contract = await contracts.GetByIdAsync(request.RevenueContractId, cancellationToken).ConfigureAwait(false) ?? throw SubscriptionBillingErrors.RevenueContractNotFound();
        var found = await obligations.ListAsync(o => o.RevenueContractId == contract.Id, cancellationToken).ConfigureAwait(false);
        var ids = found.Select(o => o.Id).ToArray();
        var rows = (await slices.ListAsync(s => ids.Contains(s.PerformanceObligationId), cancellationToken).ConfigureAwait(false)).ToLookup(s => s.PerformanceObligationId);
        IReadOnlyList<PerformanceObligationDto> presented = [.. found.OrderBy(o => o.CreatedAt).ThenBy(o => o.PobCode, StringComparer.Ordinal).Select(o => PerformanceObligationDto.From(o, [.. rows[o.Id]]))];
        return RevenueContractDto.From(contract, presented);
    }
}
