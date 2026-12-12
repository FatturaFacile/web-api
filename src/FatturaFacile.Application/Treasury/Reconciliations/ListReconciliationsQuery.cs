// <copyright file="ListReconciliationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.Reconciliations;

/// <summary>
/// Lists the bank reconciliations of the tenant, the latest period first.
/// </summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListReconciliationsQuery(GridRequest Grid) : IQuery<GridResult<BankReconciliationDto>>;
