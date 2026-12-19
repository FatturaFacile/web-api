// <copyright file="GetJobOpeningBoardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Gets the recruiting board of a job opening.</summary>
/// <param name="Id">The opening.</param>
/// <param name="Search">Keeps the candidates whose name or e-mail contains this text.</param>
public sealed record GetJobOpeningBoardQuery(Guid Id, string? Search) : IRequest<JobOpeningBoardDto>;
