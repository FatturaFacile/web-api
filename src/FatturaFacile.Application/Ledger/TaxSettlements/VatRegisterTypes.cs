// <copyright file="VatRegisterTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// The VAT registers of the ledger: the sales register reads the output VAT accounts, the purchases register the input VAT accounts.
/// </summary>
public static class VatRegisterTypes
{
    /// <summary>
    /// The sales register.
    /// </summary>
    public const string Sales = "sales";

    /// <summary>
    /// The purchases register.
    /// </summary>
    public const string Purchases = "purchases";

    /// <summary>
    /// Gets every register type.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Sales, Purchases];
}
