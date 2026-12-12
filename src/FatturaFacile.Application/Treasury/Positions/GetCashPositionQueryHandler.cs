// <copyright file="GetCashPositionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.Positions;

/// <summary>
/// Handles <see cref="GetCashPositionQuery"/> (Laravel "LiquidityForecastService::position").
/// </summary>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="cashRegisters">The cash registers.</param>
/// <param name="clock">The clock.</param>
public sealed class GetCashPositionQueryHandler(IRepository<BankAccount> bankAccounts, IRepository<CashRegister> cashRegisters, IDateTimeProvider clock)
    : IRequestHandler<GetCashPositionQuery, CashPositionDto>
{
    /// <inheritdoc/>
    public Task<CashPositionDto> Handle(GetCashPositionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<CashPositionDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var accounts = (await bankAccounts.ListAsync(a => a.IsActive, cancellationToken).ConfigureAwait(false))
            .OrderBy(a => a.Currency, StringComparer.Ordinal)
            .ThenBy(a => a.BankName, StringComparer.Ordinal)
            .ToList();
        var registers = (await cashRegisters.ListAsync(r => r.IsActive, cancellationToken).ConfigureAwait(false))
            .OrderBy(r => r.Currency, StringComparer.Ordinal)
            .ThenBy(r => r.Code, StringComparer.Ordinal)
            .ToList();
        var currencies = accounts.Select(a => a.Currency).Concat(registers.Select(r => r.Currency)).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal);
        var totals = currencies.Select(currency =>
        {
            var bank = accounts.Where(a => string.Equals(a.Currency, currency, StringComparison.Ordinal)).Sum(a => a.CurrentBalance);
            var cash = registers.Where(r => string.Equals(r.Currency, currency, StringComparison.Ordinal)).Sum(r => r.CurrentBalance);
            return new CashPositionTotalDto(currency, bank, cash, bank + cash);
        }).ToList();
        return new CashPositionDto(
            clock.UtcNow,
            [.. accounts.Select(a => new CashPositionAccountDto(a.Id, a.BankName, a.Iban, a.Currency, a.CurrentBalance, a.AvailableBalance, a.OverdraftLimit))],
            [.. registers.Select(r => new CashPositionRegisterDto(r.Id, r.Code, r.Currency, r.CurrentBalance))],
            totals);
    }
}
