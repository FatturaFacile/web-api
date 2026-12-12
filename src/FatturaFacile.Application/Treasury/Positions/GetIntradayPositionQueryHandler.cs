// <copyright file="GetIntradayPositionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Treasury.Positions;

/// <summary>
/// Handles <see cref="GetIntradayPositionQuery"/>: the active bank accounts grouped by currency, with the totals of the euro accounts
/// as the base totals (Laravel "TreasuryPositionService::getIntradayPosition").
/// </summary>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="clock">The clock.</param>
public sealed class GetIntradayPositionQueryHandler(IRepository<BankAccount> bankAccounts, ITenantProvider tenantProvider, IDateTimeProvider clock)
    : IRequestHandler<GetIntradayPositionQuery, IntradayPositionDto>
{
    /// <summary>The currency of the totals.</summary>
    public const string BaseCurrency = "EUR";

    /// <inheritdoc/>
    public Task<IntradayPositionDto> Handle(GetIntradayPositionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntradayPositionDto> HandleCoreAsync(GetIntradayPositionQuery request, CancellationToken cancellationToken)
    {
        var currency = string.IsNullOrEmpty(request.Currency) ? null : request.Currency.ToUpperInvariant();
        var accounts = await bankAccounts.ListAsync(a => a.IsActive && (currency == null || a.Currency == currency), cancellationToken).ConfigureAwait(false);
        var positions = accounts
            .OrderBy(a => a.Currency, StringComparer.Ordinal)
            .ThenBy(a => a.BankName, StringComparer.Ordinal)
            .GroupBy(a => a.Currency, StringComparer.Ordinal)
            .Select(group => new IntradayCurrencyDto(
                group.Key,
                group.Sum(a => a.CurrentBalance),
                group.Sum(a => a.AvailableBalance),
                group.Sum(a => a.OverdraftLimit),
                group.Count(),
                [.. group.Select(a => new IntradayAccountDto(a.Id, a.BankName, a.Iban, a.AccountType, a.CurrentBalance, a.AvailableBalance, a.OverdraftLimit))]))
            .ToList();
        var baseAccounts = positions.Where(p => string.Equals(p.Currency, BaseCurrency, StringComparison.Ordinal)).ToList();
        return new IntradayPositionDto(
            clock.UtcNow,
            tenantProvider.TenantId,
            request.CompanyId,
            BaseCurrency,
            baseAccounts.Sum(p => p.LedgerBalance),
            baseAccounts.Sum(p => p.AvailableBalance),
            baseAccounts.Sum(p => p.OverdraftLimit),
            positions);
    }
}
