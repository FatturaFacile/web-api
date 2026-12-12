// <copyright file="CashPaymentMethods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// The ways money passes through a cash register (Laravel "StoreCashMovementRequest": cash or cheque).
/// </summary>
public static class CashPaymentMethods
{
    /// <summary>Banknotes and coins.</summary>
    public const string Cash = "cash";

    /// <summary>A cheque.</summary>
    public const string Cheque = "cheque";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Cash, Cheque];
}
