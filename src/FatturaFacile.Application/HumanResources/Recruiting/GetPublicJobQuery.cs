// <copyright file="GetPublicJobQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Gets one published job of a company.</summary>
/// <param name="Slug">The careers slug.</param>
/// <param name="Id">The job opening.</param>
/// <param name="Locale">The language of the texts, or <see langword="null"/>.</param>
public sealed record GetPublicJobQuery(string? Slug, Guid Id, string? Locale) : IRequest<PublicJobDto>;
