// <copyright file="GetGovRiskQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Gets a risk with its controls.</summary>
/// <param name="Id">The record.</param>
public sealed record GetGovRiskQuery(Guid Id) : IRequest<GovRiskDto>;
