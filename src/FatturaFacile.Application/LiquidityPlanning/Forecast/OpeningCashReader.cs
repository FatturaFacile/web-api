// <copyright file="OpeningCashReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LiquidityPlanning.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>Reads the balances of the active bank accounts and cash registers in the currency of the forecast.</summary>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="cashRegisters">The cash registers.</param>
public sealed class OpeningCashReader(IRepository<BankAccount> bankAccounts, IRepository<CashRegister> cashRegisters)
{
    /// <summary>Reads the opening cash.</summary>
    /// <param name="currency">The currency.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cash and its accounts.</returns>
    public Task<OpeningCash> ReadAsync(string currency, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);
        return ReadCoreAsync(currency, cancellationToken);
    }

    private async Task<OpeningCash> ReadCoreAsync(string currency, CancellationToken cancellationToken)
    {
        var banks = await bankAccounts.ListAsync(a => a.IsActive && a.Currency == currency, cancellationToken).ConfigureAwait(false);
        var registers = await cashRegisters.ListAsync(r => r.IsActive && r.Currency == currency, cancellationToken).ConfigureAwait(false);
        List<OpeningAccountDto> accounts =
        [
            .. banks.OrderBy(a => a.BankName, StringComparer.Ordinal).Select(a => new OpeningAccountDto { Id = a.Id.ToString("D"), BankName = a.BankName, Iban = a.Iban, Currency = currency, Balance = LiquidityFormat.Money(a.CurrentBalance) }),
            .. registers.OrderBy(r => r.Code, StringComparer.Ordinal).Select(r => new OpeningAccountDto { Id = r.Id.ToString("D"), BankName = r.Code, Currency = currency, Balance = LiquidityFormat.Money(r.CurrentBalance) }),
        ];
        return new OpeningCash(LiquidityFormat.Round2(banks.Sum(a => a.CurrentBalance) + registers.Sum(r => r.CurrentBalance)), accounts);
    }
}
