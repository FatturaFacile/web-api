// <copyright file="KpiDeepLinkDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Where the source documents open in the application.</summary>
/// <param name="Route">The route.</param>
/// <param name="Query">The query of the route.</param>
public sealed record KpiDeepLinkDto(string Route, IReadOnlyDictionary<string, object> Query);
