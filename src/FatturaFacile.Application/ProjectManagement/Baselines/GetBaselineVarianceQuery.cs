// <copyright file="GetBaselineVarianceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Baselines;

/// <summary>Compares the current WBS with a baseline.</summary>
/// <param name="ProjectId">The project.</param>
/// <param name="BaselineId">The baseline.</param>
public sealed record GetBaselineVarianceQuery(Guid ProjectId, Guid BaselineId) : IRequest<BaselineVarianceDto>;
