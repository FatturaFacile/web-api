// <copyright file="YearEndOpeningRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Accounting;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Closing;

/// <summary>
/// The request to post the opening entry of the next year: the balance sheet balances of the closed year are carried forward.
/// </summary>
/// <param name="Year">The closed fiscal year.</param>
/// <param name="NextYear">The next fiscal year, or <see langword="null"/> when there is none and it cannot be opened.</param>
/// <param name="FirstPeriod">The first period of the next year, or <see langword="null"/> without a next year.</param>
/// <param name="Book">The ledger book.</param>
/// <param name="Actor">The user who carries the balances forward.</param>
public sealed record YearEndOpeningRequest(FiscalYear Year, FiscalYear? NextYear, FiscalPeriod? FirstPeriod, LedgerBook Book, Guid Actor);
