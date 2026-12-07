// <copyright file="VatPeriodCalculation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// The calculation of a VAT period that was not stored: the settlement the figures were applied to and the VAT basis of the
/// jurisdiction.
/// </summary>
/// <param name="Settlement">The calculated settlement (not saved).</param>
/// <param name="Basis">The VAT basis (agreed or received) when the jurisdiction has one, otherwise <see langword="null"/>.</param>
public sealed record VatPeriodCalculation(VatSettlement Settlement, string? Basis);
