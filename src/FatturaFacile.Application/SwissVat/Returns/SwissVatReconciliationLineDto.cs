// <copyright file="SwissVatReconciliationLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// One line of the reconciliation between a Swiss VAT return and the VAT accounts of the general ledger.
/// </summary>
/// <param name="Code">The line: "output_tax" or "input_tax".</param>
/// <param name="Label">The description of the line.</param>
/// <param name="ReturnAmount">The amount of the return.</param>
/// <param name="LedgerAmount">The amount of the ledger.</param>
/// <param name="Difference">The ledger amount minus the return amount.</param>
/// <param name="Matched">Whether the difference is within the rounding tolerance.</param>
public sealed record SwissVatReconciliationLineDto(string Code, string Label, string ReturnAmount, string LedgerAmount, string Difference, bool Matched);
