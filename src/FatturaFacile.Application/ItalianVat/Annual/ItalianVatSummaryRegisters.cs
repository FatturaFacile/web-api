// <copyright file="ItalianVatSummaryRegisters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Annual;

/// <summary>
/// The three VAT registers of the annual summary.
/// </summary>
/// <param name="Sales">The sales register.</param>
/// <param name="Purchases">The purchases register.</param>
/// <param name="Receipts">The receipts register.</param>
public sealed record ItalianVatSummaryRegisters(ItalianVatSummaryRegister Sales, ItalianVatSummaryRegister Purchases, ItalianVatSummaryRegister Receipts);
