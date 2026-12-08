// <copyright file="GetEbillDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissEbill;
using MediatR;

namespace FatturaFacile.Application.SwissEbill.Transmissions;

/// <summary>
/// Handles <see cref="GetEbillDashboardQuery"/>.
/// </summary>
/// <param name="transmissions">The transmissions.</param>
/// <param name="executor">The query executor.</param>
public sealed class GetEbillDashboardQueryHandler(IRepository<EbillTransmission> transmissions, IQueryExecutor executor)
    : IRequestHandler<GetEbillDashboardQuery, EbillDashboardDto>
{
    /// <inheritdoc />
    public Task<EbillDashboardDto> Handle(GetEbillDashboardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static EbillDashboardStage Stage(IReadOnlyList<(string Status, string Currency, decimal Amount)> rows, params string[] statuses)
    {
        var matching = rows.Where(r => statuses.Contains(r.Status, StringComparer.Ordinal)).ToList();
        var amounts = matching
            .GroupBy(r => r.Currency, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.Sum(r => r.Amount), StringComparer.Ordinal);
        return new EbillDashboardStage(matching.Count, amounts);
    }

    private async Task<EbillDashboardDto> HandleCoreAsync(GetEbillDashboardQuery request, CancellationToken cancellationToken)
    {
        var query = EbillTransmissionListing.CreatedWithin(transmissions.Query(), request.Filter)
            .Select(t => new { t.Status, t.Currency, t.InvoiceAmount });
        var found = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        var rows = found.Select(r => (r.Status, r.Currency, r.InvoiceAmount)).ToList();
        return new EbillDashboardDto(
            Stage(
                rows,
                EbillTransmissionStatuses.Transmitted,
                EbillTransmissionStatuses.DeliveredToEbanking,
                EbillTransmissionStatuses.ApprovedByDebtor,
                EbillTransmissionStatuses.RejectedByDebtor,
                EbillTransmissionStatuses.PaidReconciled),
            Stage(rows, EbillTransmissionStatuses.Transmitted, EbillTransmissionStatuses.DeliveredToEbanking),
            Stage(rows, EbillTransmissionStatuses.ApprovedByDebtor),
            Stage(rows, EbillTransmissionStatuses.RejectedByDebtor),
            Stage(rows, EbillTransmissionStatuses.PaidReconciled),
            Stage(rows, EbillTransmissionStatuses.FailedTechnical));
    }
}
