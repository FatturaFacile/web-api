// <copyright file="GetLookupsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Lookups;

/// <summary>
/// Gets the enumerations of the agent commissions.
/// </summary>
public sealed record GetLookupsQuery : IRequest<LookupsDto>;
