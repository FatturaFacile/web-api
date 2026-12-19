// <copyright file="GetJobFeedRssQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Gets the RSS 2.0 job feed of a company.</summary>
/// <param name="Slug">The careers slug.</param>
/// <param name="Locale">The language of the texts, or <see langword="null"/> for every published language.</param>
public sealed record GetJobFeedRssQuery(string? Slug, string? Locale) : IRequest<string>;
