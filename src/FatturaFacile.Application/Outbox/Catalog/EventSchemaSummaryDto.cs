// <copyright file="EventSchemaSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Outbox.Catalog;

/// <summary>A published contract version in the catalog.</summary>
/// <param name="EventType">The event type.</param>
/// <param name="Version">The version.</param>
/// <param name="Title">The title of the schema.</param>
/// <param name="Description">The description of the schema.</param>
public sealed record EventSchemaSummaryDto(string EventType, int Version, string? Title, string? Description);
