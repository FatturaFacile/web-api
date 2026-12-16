// <copyright file="FxSafeHarbourVerdict.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Accounting;

/// <summary>
/// The outcome of the safe harbour validation of a rate (Laravel "SafeHarbourVerdict"). The delta is the applied rate against the limit in percentage
/// points (negative: outside the safe harbour). A breach risks the requalification of the gap as a hidden profit distribution subject to the Swiss
/// withholding tax: the gap interest is the base, the tax is shown on the base and grossed up.
/// </summary>
/// <param name="Status">The verdict, one of the safe harbour statuses.</param>
/// <param name="AppliedRate">The rate that was applied, in percent.</param>
/// <param name="ReferenceRate">The safe harbour rate, in percent.</param>
/// <param name="Delta">The applied rate against the limit, in percentage points.</param>
/// <param name="HiddenDistributionBase">The base of the hidden distribution.</param>
/// <param name="WithholdingTaxRate">The withholding tax rate, in percent.</param>
/// <param name="WithholdingTaxAmount">The withholding tax on the base.</param>
/// <param name="WithholdingTaxGrossedUp">The withholding tax when the company bears it.</param>
/// <param name="MessageCode">The code of the explanation.</param>
/// <param name="CircularReference">The circular the safe harbour rate comes from.</param>
public sealed record FxSafeHarbourVerdict(
    string Status,
    decimal AppliedRate,
    decimal? ReferenceRate,
    decimal? Delta,
    decimal HiddenDistributionBase,
    decimal WithholdingTaxRate,
    decimal WithholdingTaxAmount,
    decimal WithholdingTaxGrossedUp,
    string MessageCode,
    string? CircularReference);
