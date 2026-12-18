// <copyright file="ListFinancialSnapshotsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>Lists the financial snapshots of a project, latest first.</summary>
/// <param name="ProjectId">The project.</param>
/// <param name="Grid">The grid request.</param>
public sealed record ListFinancialSnapshotsQuery(Guid ProjectId, GridRequest Grid) : IQuery<GridResult<FinancialSnapshotDto>>;
