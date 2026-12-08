// <copyright file="ItalianVatAnnualInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.ItalianVat.Annual;

/// <summary>
/// What the annual reconciliation is calculated from.
/// </summary>
/// <param name="Year">The year.</param>
/// <param name="Settlements">Every Italian settlement of the year, final or not.</param>
/// <param name="ProRata">The pro-rata recorded for the year.</param>
/// <param name="ProRataPurchases">The purchase lines of the year registered with pro-rata.</param>
/// <param name="LedgerBalance">Credit minus debit of the year on the Erario c/IVA account.</param>
public sealed record ItalianVatAnnualInput(
    int Year,
    IReadOnlyList<VatSettlement> Settlements,
    ItalianVatProRataRate? ProRata,
    IReadOnlyList<ItalianVatRegisterEntry> ProRataPurchases,
    decimal LedgerBalance);
