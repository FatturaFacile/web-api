// <copyright file="GetOpenBankingAccountQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Treasury.Common;
using MediatR;

namespace FatturaFacile.Application.Treasury.OpenBanking;

/// <summary>Handles <see cref="GetOpenBankingAccountQuery"/> (Laravel "OpenBankingService::accountInformation").</summary>
/// <param name="gateway">The provider.</param>
/// <param name="access">The consent access.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class GetOpenBankingAccountQueryHandler(IOpenBankingGateway gateway, OpenBankingAccess access, ITenantCalendar calendar)
    : IRequestHandler<GetOpenBankingAccountQuery, OpenBankingAccountDto>
{
    private const int DefaultDays = 30;

    /// <inheritdoc/>
    public Task<OpenBankingAccountDto> Handle(GetOpenBankingAccountQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OpenBankingAccountDto> HandleCoreAsync(GetOpenBankingAccountQuery query, CancellationToken cancellationToken)
    {
        var consent = await access.FindAsync(query.ConsentId, cancellationToken).ConfigureAwait(false);
        var token = access.TokenOf(consent);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var from = IsoDate.TryParse(query.From, out var first) ? first : today.AddDays(-DefaultDays);
        var to = IsoDate.TryParse(query.To, out var last) ? last : today;
        var balance = await gateway.AccountBalanceAsync(token, consent.Iban, cancellationToken).ConfigureAwait(false);
        var transactions = await gateway.TransactionsAsync(token, consent.Iban, from, to, cancellationToken).ConfigureAwait(false);
        return new OpenBankingAccountDto(balance, transactions);
    }
}
