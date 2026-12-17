// <copyright file="RawSignal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;

namespace FatturaFacile.Application.ManufacturingEdge.Telemetry;

/// <summary>One value extracted from a protocol message.</summary>
/// <param name="SourceKey">The node, topic or register.</param>
/// <param name="Value">The raw value.</param>
/// <param name="OccurredAt">When it was sampled, in UTC.</param>
public sealed record RawSignal(string SourceKey, JsonNode? Value, DateTime OccurredAt);
