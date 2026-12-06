// <copyright file="ListFiscalPeriodsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.FiscalPeriods;

/// <summary>
/// Lists the fiscal periods of the active tenant by period number, optionally those of one fiscal year.
/// </summary>
/// <param name="FiscalYearId">The fiscal year as it was sent ("fiscal_year_id" query parameter); a value that is not a known identifier matches nothing.</param>
public sealed record ListFiscalPeriodsQuery(string? FiscalYearId) : IQuery<IReadOnlyList<FiscalPeriodDto>>;
