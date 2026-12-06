// <copyright file="GetFiscalYearQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.FiscalYears;

/// <summary>
/// Reads a fiscal year of the active tenant with its periods.
/// </summary>
/// <param name="Id">The fiscal year identifier.</param>
public sealed record GetFiscalYearQuery(Guid Id) : IQuery<FiscalYearDto>;
