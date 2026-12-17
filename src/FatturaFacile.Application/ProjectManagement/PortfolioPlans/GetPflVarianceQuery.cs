// <copyright file="GetPflVarianceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Compares a baseline with the current plan.</summary>
/// <param name="ProjectId">The project.</param>
/// <param name="BaselineId">The baseline.</param>
public sealed record GetPflVarianceQuery(Guid ProjectId, Guid BaselineId) : IRequest<PflVarianceDto>;
