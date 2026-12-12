// <copyright file="GetBankAccountBalanceHistoryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Treasury.Balances;

/// <summary>
/// Handles <see cref="GetBankAccountBalanceHistoryQuery"/>.
/// </summary>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="reader">The balance reader.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class GetBankAccountBalanceHistoryQueryHandler(IRepository<BankAccount> bankAccounts, BankBalanceReader reader, ITenantCalendar calendar)
    : IRequestHandler<GetBankAccountBalanceHistoryQuery, BankBalanceHistoryDto>
{
    /// <inheritdoc/>
    public Task<BankBalanceHistoryDto> Handle(GetBankAccountBalanceHistoryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static DateOnly? Day(string? text) =>
        DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;

    private async Task<BankBalanceHistoryDto> HandleCoreAsync(GetBankAccountBalanceHistoryQuery query, CancellationToken cancellationToken)
    {
        var account = await bankAccounts.GetByIdAsync(query.BankAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.BankAccountNotFound();
        var to = Day(query.ToDate) ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var from = Day(query.FromDate) ?? new DateOnly(to.Year, to.Month, 1);
        return to >= from.AddYears(1)
            ? throw TreasuryErrors.BalancePeriodTooLong()
            : await reader.HistoryAsync(account, from, to, cancellationToken).ConfigureAwait(false);
    }
}
