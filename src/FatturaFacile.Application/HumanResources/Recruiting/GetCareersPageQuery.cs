// <copyright file="GetCareersPageQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Gets the public careers page of a company by its slug.</summary>
/// <param name="Slug">The careers slug.</param>
/// <param name="Locale">The language asked for, or <see langword="null"/>.</param>
public sealed record GetCareersPageQuery(string? Slug, string? Locale) : IRequest<CareersPageDto>;
