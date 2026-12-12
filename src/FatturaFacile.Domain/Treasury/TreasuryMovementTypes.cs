// <copyright file="TreasuryMovementTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// The types of a treasury bank movement (Laravel "TreasuryBankMovement").
/// </summary>
public static class TreasuryMovementTypes
{
    /// <summary>A transfer between two bank accounts of the company.</summary>
    public const string Transfer = "transfer";

    /// <summary>A bank fee.</summary>
    public const string BankFee = "bank_fee";

    /// <summary>Interest the bank pays.</summary>
    public const string InterestIncome = "interest_income";

    /// <summary>Interest the bank charges.</summary>
    public const string InterestExpense = "interest_expense";

    /// <summary>Gets the charge types: the movements of one bank account against an expense or income account.</summary>
    public static IReadOnlyList<string> Charges { get; } = [BankFee, InterestIncome, InterestExpense];

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Transfer, BankFee, InterestIncome, InterestExpense];
}
