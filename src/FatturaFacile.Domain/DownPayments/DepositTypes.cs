// <copyright file="DepositTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DownPayments;

/// <summary>
/// The kinds of deposit.
/// </summary>
public static class DepositTypes
{
    /// <summary>Earnest money (caparra confirmatoria, Art. 1385 c.c. / Art. 158 CO).</summary>
    public const string EarnestMoney = "earnest_money_caparra_confirmatoria";

    /// <summary>A security deposit (deposito cauzionale).</summary>
    public const string SecurityDeposit = "security_deposit_cauzionale";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [EarnestMoney, SecurityDeposit];
}
