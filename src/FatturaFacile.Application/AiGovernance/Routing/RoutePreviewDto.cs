// <copyright file="RoutePreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiGovernance.Routing;

/// <summary>
/// What a route would be for the sandbox: the compliant route, or the reason there is none (Laravel "SovereignLlmRouter::preview").
/// </summary>
/// <param name="Allowed">Whether a compliant route exists.</param>
/// <param name="Reason">Why there is none.</param>
/// <param name="Route">The route.</param>
public sealed record RoutePreviewDto(bool Allowed, string? Reason, RouteDescriptionDto? Route);
