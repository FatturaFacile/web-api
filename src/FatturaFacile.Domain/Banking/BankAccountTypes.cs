// <copyright file="BankAccountTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Banking;

/// <summary>
/// The types of a bank account (Laravel "StoreBankAccountRequest").
/// </summary>
public static class BankAccountTypes
{
    /// <summary>A current account.</summary>
    public const string Checking = "checking";

    /// <summary>A savings account.</summary>
    public const string Savings = "savings";

    /// <summary>An escrow account.</summary>
    public const string Escrow = "escrow";

    /// <summary>A credit line.</summary>
    public const string CreditLine = "credit_line";

    /// <summary>The header of a cash pool.</summary>
    public const string CashPoolHeader = "cash_pool_header";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Checking, Savings, Escrow, CreditLine, CashPoolHeader];
}
