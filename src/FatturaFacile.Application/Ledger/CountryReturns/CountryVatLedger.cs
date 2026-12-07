// <copyright file="CountryVatLedger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;

namespace FatturaFacile.Application.Ledger.CountryReturns;

/// <summary>
/// The posted lines on the VAT accounts of the tax settings over a range of days.
/// </summary>
/// <param name="OutputRows">The lines on the output VAT accounts.</param>
/// <param name="InputRows">The lines on the input VAT accounts.</param>
/// <param name="Configured">Whether the tax settings name output and input VAT accounts.</param>
public sealed record CountryVatLedger(IReadOnlyList<VatLedgerRow> OutputRows, IReadOnlyList<VatLedgerRow> InputRows, bool Configured);
