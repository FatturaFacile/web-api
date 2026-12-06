// <copyright file="YearEndClosingRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Accounting;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Closing;

/// <summary>
/// The request to post the closing entry of a fiscal year: the revenue and expense accounts of the book are brought to zero against
/// retained earnings.
/// </summary>
/// <param name="Year">The fiscal year.</param>
/// <param name="ClosingPeriod">The period 13, or 12 without it, that receives the entry.</param>
/// <param name="Book">The ledger book.</param>
/// <param name="Revision">How many times the year was closed before in this period (the entry number of a repeated closing gets "-R" and this number).</param>
/// <param name="Actor">The user who closes the year.</param>
public sealed record YearEndClosingRequest(FiscalYear Year, FiscalPeriod ClosingPeriod, LedgerBook Book, int Revision, Guid Actor);
