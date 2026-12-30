// <copyright file="RetailCashMovementTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PointOfSale;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The names the retail routes use for the drawer movements of the till.</summary>
public static class RetailCashMovementTypes
{
    /// <summary>Money put in.</summary>
    public const string PayIn = "pay_in";

    /// <summary>Money taken out.</summary>
    public const string PayOut = "pay_out";

    /// <summary>Money moved to the safe.</summary>
    public const string SafeDrop = "safe_drop";

    /// <summary>Gets the kinds that can be recorded.</summary>
    public static IReadOnlyList<string> All { get; } = [PayIn, PayOut, SafeDrop];

    /// <summary>Gets the till name of a retail kind.</summary>
    /// <param name="type">The retail kind.</param>
    /// <returns>The till kind.</returns>
    public static string ToTill(string type) => type switch
    {
        PayIn => PosCashMovementTypes.CashIn,
        PayOut => PosCashMovementTypes.CashOut,
        _ => PosCashMovementTypes.SafeDrop,
    };

    /// <summary>Gets the retail name of a till kind; refunds of returns keep theirs.</summary>
    /// <param name="type">The till kind.</param>
    /// <returns>The retail kind.</returns>
    public static string FromTill(string type) => type switch
    {
        PosCashMovementTypes.CashIn => PayIn,
        PosCashMovementTypes.CashOut => PayOut,
        _ => type,
    };
}
