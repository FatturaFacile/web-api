// <copyright file="GetLoadUnitPutawaySuggestionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// The bins proposed for a whole load unit ("GET /api/v1/wms/load-units/{id}/putaway-suggestions").
/// </summary>
/// <param name="LoadUnitId">The unit.</param>
/// <param name="Limit">How many bins, 1 to 20, 5 when not sent.</param>
public sealed record GetLoadUnitPutawaySuggestionsQuery(Guid LoadUnitId, string? Limit) : IQuery<IReadOnlyList<LoadUnitPutawaySuggestionDto>>;
