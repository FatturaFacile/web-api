// <copyright file="GetCandidateOfferQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Shows the current job offer of a candidate application; the result is null when there is none.</summary>
/// <param name="ApplicationId">The application.</param>
public sealed record GetCandidateOfferQuery(Guid ApplicationId) : IRequest<JobOfferDto?>;
