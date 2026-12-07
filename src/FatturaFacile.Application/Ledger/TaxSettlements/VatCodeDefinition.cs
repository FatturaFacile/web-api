// <copyright file="VatCodeDefinition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// A VAT code of a VAT code pack.
/// </summary>
/// <param name="Code">The code.</param>
/// <param name="Description">The description.</param>
/// <param name="Rate">The rate in percent.</param>
/// <param name="Nature">The nature of an operation without VAT.</param>
/// <param name="IsSplitPayment">Whether the code is a split payment.</param>
/// <param name="IsReverseCharge">Whether the code is a reverse charge.</param>
/// <param name="EstvBox">The Swiss ESTV box.</param>
public sealed record VatCodeDefinition(
    string Code,
    string Description,
    decimal Rate,
    string? Nature = null,
    bool IsSplitPayment = false,
    bool IsReverseCharge = false,
    string? EstvBox = null);
