// <copyright file="GetRibaPortfolioQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// Handles <see cref="GetRibaPortfolioQuery"/> (Laravel "RibaPortfolioController::portfolio"): the receipts are totalled by status, and the
/// ones that wait for an outcome are listed by due date, a presented receipt past its due date being flagged overdue.
/// </summary>
/// <param name="receipts">The receipts.</param>
/// <param name="batches">The payment batches.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
public sealed class GetRibaPortfolioQueryHandler(IRepository<RibaReceipt> receipts, IRepository<PaymentBatch> batches, ITenantCalendar calendar)
    : IRequestHandler<GetRibaPortfolioQuery, RibaPortfolioDto>
{
    /// <inheritdoc/>
    public Task<RibaPortfolioDto> Handle(GetRibaPortfolioQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static DateOnly? Date(string? value) =>
        string.IsNullOrEmpty(value) ? null : DateOnly.ParseExact(value, GetRibaPortfolioQueryValidator.DateFormat, CultureInfo.InvariantCulture);

    private async Task<RibaPortfolioDto> HandleCoreAsync(GetRibaPortfolioQuery query, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var first = Date(query.DueFrom) ?? DateOnly.MinValue;
        var last = Date(query.DueTo) ?? DateOnly.MaxValue;
        var batchIds = Guid.TryParse(query.BankAccountId, out var accountId)
            ? (await batches.ListAsync(b => b.BankAccountId == accountId, cancellationToken).ConfigureAwait(false)).Select(b => b.Id).ToList()
            : null;
        var found = batchIds is null
            ? await receipts.ListAsync(r => r.DueDate >= first && r.DueDate <= last, cancellationToken).ConfigureAwait(false)
            : await receipts.ListAsync(r => batchIds.Contains(r.PaymentBatchId) && r.DueDate >= first && r.DueDate <= last, cancellationToken).ConfigureAwait(false);
        var stored = found.OrderBy(r => r.DueDate).ThenBy(r => r.ReceiptNumber).ToList();
        var byStatus = stored
            .GroupBy(r => r.Status, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => new RibaStatusTotalDto(g.Count(), Math.Round(g.Sum(r => r.Amount), 2, MidpointRounding.AwayFromZero)), StringComparer.Ordinal);
        var open = stored
            .Where(r => r.IsOpen)
            .Select(r => new RibaOpenReceiptDto(
                r.Id,
                r.PaymentBatchId,
                r.InvoiceId,
                r.ReceiptNumber,
                r.DebtorName,
                r.DueDate,
                r.Amount,
                r.Status,
                string.Equals(r.Status, RibaReceiptStatuses.Presented, StringComparison.Ordinal) && r.DueDate < today))
            .ToList();
        return new RibaPortfolioDto(byStatus, open);
    }
}
