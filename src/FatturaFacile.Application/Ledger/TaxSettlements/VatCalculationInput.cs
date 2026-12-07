// <copyright file="VatCalculationInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// What the calculation of a VAT settlement works on.
/// </summary>
/// <param name="Range">The period.</param>
/// <param name="Country">The ISO country of the tenant.</param>
/// <param name="Settings">The VAT settings (the defaults when the tenant never saved them).</param>
/// <param name="OutputRows">The lines posted on the output VAT accounts in the period.</param>
/// <param name="InputRows">The lines posted on the input VAT accounts in the period.</param>
/// <param name="Previous">The settlement of the period before, if any.</param>
public sealed record VatCalculationInput(
    VatPeriodRange Range,
    string Country,
    VatTaxSettingValues Settings,
    IReadOnlyList<VatLedgerRow> OutputRows,
    IReadOnlyList<VatLedgerRow> InputRows,
    VatSettlement? Previous);
