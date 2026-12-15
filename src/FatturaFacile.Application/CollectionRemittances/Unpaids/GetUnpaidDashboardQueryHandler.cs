// <copyright file="GetUnpaidDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CollectionRemittances.Unpaids;

/// <summary>Handles <see cref="GetUnpaidDashboardQuery"/>.</summary>
/// <param name="returns">The returns.</param>
/// <param name="notes">The debit notes.</param>
/// <param name="ratings">The ratings.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetUnpaidDashboardQueryHandler(
    IRepository<UnpaidReturn> returns,
    IRepository<PenaltyDebitNote> notes,
    IRepository<CustomerCollectionRating> ratings,
    UnpaidPresenter presenter) : IRequestHandler<GetUnpaidDashboardQuery, UnpaidDashboardDto>
{
    /// <inheritdoc/>
    public Task<UnpaidDashboardDto> Handle(GetUnpaidDashboardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static DateOnly? Day(string? value) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;

    private static int Number(string? value, int fallback) =>
        int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) && number > 0 ? number : fallback;

    private static bool Matches(UnpaidReturn row, GetUnpaidDashboardQuery request, DateOnly? from, DateOnly? to)
    {
        var inPeriod = !(row.ReturnDate < from) && !(row.ReturnDate > to);
        var reason = string.IsNullOrEmpty(request.ReasonCode) || string.Equals(row.ReasonCode, request.ReasonCode, StringComparison.Ordinal);
        var type = string.IsNullOrEmpty(request.ReturnType) || string.Equals(row.ReturnType, request.ReturnType, StringComparison.Ordinal);
        return inPeriod && reason && type;
    }

    private async Task<UnpaidDashboardDto> HandleCoreAsync(GetUnpaidDashboardQuery request, CancellationToken cancellationToken)
    {
        var from = Day(request.From);
        var to = Day(request.To);
        Guid? customer = null;
        if (!string.IsNullOrEmpty(request.CustomerId))
        {
            customer = Guid.TryParse(request.CustomerId, out var parsed) ? parsed : Guid.Empty;
        }

        var rows = (await returns.ListAsync(r => customer == null || r.CustomerId == customer, cancellationToken).ConfigureAwait(false))
            .Where(r => Matches(r, request, from, to))
            .OrderByDescending(r => r.ReturnDate)
            .ThenByDescending(r => r.Id)
            .ToList();
        var noteIds = rows.Select(r => r.PenaltyDebitNoteId ?? Guid.Empty).ToHashSet();
        var paid = await notes.ListAsync(n => noteIds.Contains(n.Id) && n.Status == PenaltyDebitNote.Paid, cancellationToken).ConfigureAwait(false);
        var risky = await ratings.ListAsync(r => r.RiskStatus == "HIGH" || r.RiskStatus == "BLOCKED", cancellationToken).ConfigureAwait(false);
        var reasons = rows
            .GroupBy(r => r.ReasonCode, StringComparer.Ordinal)
            .Select(g => new UnpaidReasonDto(g.Key, g.Count(), g.Sum(r => r.OriginalAmount)))
            .OrderByDescending(r => r.Count)
            .ThenBy(r => r.ReasonCode, StringComparer.Ordinal)
            .ToList();
        var size = Math.Min(Number(request.PerPage, 25), 100);
        var page = Number(request.Page, 1);
        var shown = rows.Skip((int)Math.Min((page - 1L) * size, int.MaxValue)).Take(size).ToList();
        var kpis = new UnpaidKpisDto(rows.Sum(r => r.OriginalAmount), rows.Count, rows.Sum(r => r.BankCharges), rows.Sum(r => r.PenaltyRebill), paid.Sum(n => n.Amount), risky.Count);
        return new UnpaidDashboardDto(kpis, reasons, await presenter.PresentAsync(shown, cancellationToken).ConfigureAwait(false), page, size, rows.Count, Math.Max(1, (rows.Count + size - 1) / size));
    }
}
