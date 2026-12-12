// <copyright file="GetBankBalancesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Treasury.Common;
using MediatR;

namespace FatturaFacile.Application.Treasury.Balances;

/// <summary>
/// Handles <see cref="GetBankBalancesQuery"/>.
/// </summary>
/// <param name="reader">The balance reader.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class GetBankBalancesQueryHandler(BankBalanceReader reader, ITenantCalendar calendar)
    : IRequestHandler<GetBankBalancesQuery, IReadOnlyList<BankAccountBalanceDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<BankAccountBalanceDto>> Handle(GetBankBalancesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<BankAccountBalanceDto>> HandleCoreAsync(GetBankBalancesQuery query, CancellationToken cancellationToken)
    {
        var date = DateOnly.TryParseExact(query.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var given)
            ? given
            : await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return await reader.BalancesAtAsync(date, cancellationToken).ConfigureAwait(false);
    }
}
