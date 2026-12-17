// <copyright file="ListBorderMunicipalitiesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.CrossBorder;

/// <summary>Searches the border municipalities.</summary>
/// <param name="Search">Name or ISTAT code.</param>
public sealed record ListBorderMunicipalitiesQuery(string? Search) : IRequest<IReadOnlyList<BorderMunicipalityDto>>;
