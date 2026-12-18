// <copyright file="GetProjectForecastQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Reports;

/// <summary>Reads the forecast to completion of a project.</summary>
/// <param name="ProjectId">The project.</param>
public sealed record GetProjectForecastQuery(Guid ProjectId) : IQuery<ProjectForecastDto>;
