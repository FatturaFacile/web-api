// <copyright file="GetCandidateApplicationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Shows a candidate application with its history, consent and current offer.</summary>
/// <param name="Id">The application.</param>
public sealed record GetCandidateApplicationQuery(Guid Id) : IRequest<CandidateApplicationDto>;
