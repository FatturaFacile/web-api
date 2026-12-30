// <copyright file="EventSchemaDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Outbox.Catalog;

/// <summary>A published contract version with its JSON Schema.</summary>
/// <param name="EventType">The event type.</param>
/// <param name="Version">The version.</param>
/// <param name="Schema">The JSON Schema document.</param>
public sealed record EventSchemaDto(string EventType, int Version, JsonElement Schema);
