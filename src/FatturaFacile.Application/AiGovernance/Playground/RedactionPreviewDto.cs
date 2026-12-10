// <copyright file="RedactionPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiGovernance.Routing;

namespace FatturaFacile.Application.AiGovernance.Playground;

/// <summary>
/// What the gateway would do with a text (Laravel "PlaygroundService::testRedaction").
/// </summary>
/// <param name="Original">The text as it was sent.</param>
/// <param name="Redacted">The text with placeholders.</param>
/// <param name="RedactionMode">The mode that was asked for.</param>
/// <param name="Entities">The placeholders.</param>
/// <param name="Counts">The occurrences by kind of personal data.</param>
/// <param name="EntityCount">The pieces of personal data found.</param>
/// <param name="Routing">The route the text would take.</param>
/// <param name="RequiresHitl">Whether a human review would follow.</param>
/// <param name="ActionCategory">The action category.</param>
public sealed record RedactionPreviewDto(
    string Original,
    string Redacted,
    string RedactionMode,
    IReadOnlyList<RedactedEntityDto> Entities,
    IReadOnlyDictionary<string, int> Counts,
    int EntityCount,
    RoutePreviewDto Routing,
    bool RequiresHitl,
    string ActionCategory);
