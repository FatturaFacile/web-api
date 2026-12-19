// <copyright file="ListFrontierMunicipalitiesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Lists the municipalities of the 20 km border zone: the shared list and the ones of the company.</summary>
/// <param name="Filter">The search text.</param>
public sealed record ListFrontierMunicipalitiesQuery(FrontierFilter Filter) : IQuery<IReadOnlyList<FrontierMunicipalityDto>>, IFrontierFiltered;
