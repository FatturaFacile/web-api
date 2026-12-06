// <copyright file="GetFiscalPeriodQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.FiscalPeriods;

/// <summary>
/// Reads a fiscal period of the active tenant.
/// </summary>
/// <param name="Id">The fiscal period identifier.</param>
public sealed record GetFiscalPeriodQuery(Guid Id) : IQuery<FiscalPeriodDto>;
