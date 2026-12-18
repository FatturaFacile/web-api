// <copyright file="GetProjectProfitabilityQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Reports;

/// <summary>Reads the profitability of a project.</summary>
/// <param name="ProjectId">The project.</param>
public sealed record GetProjectProfitabilityQuery(Guid ProjectId) : IQuery<ProjectProfitabilityDto>;
