// <copyright file="GetSwissAnhangQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.SwissAnhang;

/// <summary>
/// Reads the notes (Anhang) of the annual accounts of a fiscal year (Laravel "FinancialStatementController@swissAnhang").
/// </summary>
/// <param name="FiscalYearId">The fiscal year.</param>
public sealed record GetSwissAnhangQuery(Guid FiscalYearId) : IQuery<SwissAnhangDto>;
