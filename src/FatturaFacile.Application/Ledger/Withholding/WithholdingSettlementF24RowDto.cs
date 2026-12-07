// <copyright file="WithholdingSettlementF24RowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Withholding;

/// <summary>
/// A row of the F24 form of a withholding settlement.
/// </summary>
/// <param name="TaxCode">The F24 tax code (codice tributo).</param>
/// <param name="ReferencePeriod">The label of the period the tax was withheld in.</param>
/// <param name="Amount">The amount to pay for the code.</param>
public sealed record WithholdingSettlementF24RowDto(string TaxCode, string ReferencePeriod, string Amount);
