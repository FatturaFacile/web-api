// <copyright file="ListRevenueRecognitionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Recognition;

/// <summary>Lists the revenue recognition runs of a project, the latest date first.</summary>
/// <param name="ProjectId">The project.</param>
/// <param name="Grid">The grid request.</param>
public sealed record ListRevenueRecognitionsQuery(Guid ProjectId, GridRequest Grid) : IQuery<GridResult<RevenueRecognitionDto>>;
