// <copyright file="ListCostLedgerQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>Lists the lines of the analytical cost ledger of a project, latest posting first.</summary>
/// <param name="ProjectId">The project.</param>
/// <param name="Grid">The grid request.</param>
public sealed record ListCostLedgerQuery(Guid ProjectId, GridRequest Grid) : IQuery<GridResult<CostLedgerEntryDto>>;
