// <copyright file="ListJournalsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Lists the journals of the tenant by posting date, newest first (Laravel "JournalEntryController@index").
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status filter.</param>
/// <param name="FiscalPeriodId">The fiscal period filter.</param>
/// <param name="FiscalYearId">The fiscal year filter.</param>
/// <param name="FiduciaryVerified">The fiduciary verification filter.</param>
public sealed record ListJournalsQuery(GridRequest Grid, string? Status, Guid? FiscalPeriodId, Guid? FiscalYearId, bool? FiduciaryVerified)
    : IQuery<GridResult<JournalDto>>;
