// <copyright file="GetSizeRecommendationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AdventureParks.Waivers;

/// <summary>
/// Recommends the harness size for a height and a weight. The numbers arrive as the query string text and are validated before they
/// are read.
/// </summary>
/// <param name="HeightCm">The height in centimetres.</param>
/// <param name="WeightKg">The weight in kilograms.</param>
public sealed record GetSizeRecommendationQuery(string? HeightCm, string? WeightKg) : IRequest<SizeRecommendationDto>;
