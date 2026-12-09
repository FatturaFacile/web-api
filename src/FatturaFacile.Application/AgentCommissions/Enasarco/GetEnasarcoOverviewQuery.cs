// <copyright file="GetEnasarcoOverviewQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Enasarco;

/// <summary>
/// Gets the yearly Enasarco and FIRR position of the agents under the Italian regime.
/// </summary>
/// <param name="Year">The year, 2000 to 2100; the current year when blank.</param>
/// <param name="AgentProfileId">Only this agent profile.</param>
public sealed record GetEnasarcoOverviewQuery(string? Year, string? AgentProfileId) : IRequest<EnasarcoOverviewDto>;
