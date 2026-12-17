// <copyright file="GetPflTreeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Reads a project with its WBS, links and baselines.</summary>
/// <param name="Id">The project.</param>
public sealed record GetPflTreeQuery(Guid Id) : IRequest<PflTreeDto>;
