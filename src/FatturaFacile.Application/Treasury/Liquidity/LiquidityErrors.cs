// <copyright file="LiquidityErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Treasury.Liquidity;

/// <summary>
/// The business errors of the liquidity management, worded like the Laravel "LiquidityManagementService" exceptions.
/// </summary>
public static class LiquidityErrors
{
    /// <summary>The code of a missing cash pool.</summary>
    public const string CashPoolNotFoundCode = "treasury_cash_pool_not_found";

    /// <summary>The code of a transfer between accounts in two currencies.</summary>
    public const string IntercompanyCurrencyCode = "treasury_intercompany_currency_mismatch";

    /// <summary>The cash pool does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException CashPoolNotFound() => new(CashPoolNotFoundCode, "The cash pool does not exist.", parameters: null);

    /// <summary>The two bank accounts hold different currencies.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException IntercompanyCurrency() =>
        new(IntercompanyCurrencyCode, "destination_bank_account_id", "An internal transfer moves money between accounts in the same currency.");
}
