// <copyright file="GetJobOpeningQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Gets a job opening.</summary>
/// <param name="Id">The opening.</param>
public sealed record GetJobOpeningQuery(Guid Id) : IRequest<JobOpeningDto>;
