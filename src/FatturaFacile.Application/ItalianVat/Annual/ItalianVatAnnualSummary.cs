// <copyright file="ItalianVatAnnualSummary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Annual;

/// <summary>
/// The working summary the annual VAT declaration is prepared from. It is not the telematic file of the Agenzia delle
/// Entrate.
/// </summary>
/// <param name="Year">The year.</param>
/// <param name="Taxpayer">The taxpayer.</param>
/// <param name="Status">The status of the reconciliation.</param>
/// <param name="IsReconciled">Whether the year reconciles.</param>
/// <param name="Registers">The registers (sections VE and VF).</param>
/// <param name="Settlements">The periodic settlements (section VH).</param>
/// <param name="Result">The annual result (sections VL and VX).</param>
public sealed record ItalianVatAnnualSummary(
    int Year,
    ItalianVatTaxpayer Taxpayer,
    string Status,
    bool IsReconciled,
    ItalianVatSummaryRegisters Registers,
    IReadOnlyList<ItalianVatAnnualPeriod> Settlements,
    ItalianVatAnnualResult Result);
