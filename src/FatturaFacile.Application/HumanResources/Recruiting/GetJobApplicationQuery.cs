// <copyright file="GetJobApplicationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Gets a job application with its stage history and its interview notes.</summary>
/// <param name="Id">The application.</param>
public sealed record GetJobApplicationQuery(Guid Id) : IRequest<JobApplicationDto>;
