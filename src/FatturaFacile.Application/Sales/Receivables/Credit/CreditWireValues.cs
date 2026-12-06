// <copyright file="CreditWireValues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Receivables;

namespace FatturaFacile.Application.Sales.Receivables.Credit;

/// <summary>
/// The accepted wire values and the numeric bounds of the credit management requests.
/// </summary>
public static class CreditWireValues
{
    /// <summary>
    /// The largest amount a credit field accepts.
    /// </summary>
    public const decimal MaxAmount = 9_999_999_999_999m;

    /// <summary>
    /// The largest number of overdue days a credit limit tolerates.
    /// </summary>
    public const int MaxOverdueDays = 3650;

    /// <summary>
    /// The largest percentage of an insured cover.
    /// </summary>
    public const decimal MaxPercentage = 100m;

    /// <summary>
    /// The largest number of decimals of an amount.
    /// </summary>
    public const int AmountDecimals = 2;

    /// <summary>
    /// The length of a currency code.
    /// </summary>
    public const int CurrencyLength = 3;

    /// <summary>
    /// The shortest reason of a credit override.
    /// </summary>
    public const int OverrideReasonMinLength = 5;

    /// <summary>
    /// The longest reason, note or revoke reason.
    /// </summary>
    public const int NoteMaxLength = 2000;

    /// <summary>
    /// Gets the reaction policies of a credit limit ("warning", "block_order", "block_delivery_note", "credit_hold").
    /// </summary>
    public static IReadOnlyList<string> Reactions { get; } =
        [.. Enum.GetValues<CreditReactionPolicy>().Select(policy => policy.ToWire())];

    /// <summary>
    /// Gets the scopes of a credit override ("all", "order", "delivery_note").
    /// </summary>
    public static IReadOnlyList<string> OverrideScopes { get; } =
        [.. Enum.GetValues<CreditScope>().Select(scope => scope.ToWire())];

    /// <summary>
    /// Gets the scopes of a credit check ("order", "delivery_note").
    /// </summary>
    public static IReadOnlyList<string> CheckScopes { get; } =
        [.. Enum.GetValues<CreditScope>().Where(scope => scope != CreditScope.All).Select(scope => scope.ToWire())];
}
