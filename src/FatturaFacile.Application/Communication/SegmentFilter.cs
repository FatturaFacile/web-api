// <copyright file="SegmentFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Communication;

/// <summary>One stored condition of a segment.</summary>
/// <param name="Field">The field, or "consent".</param>
/// <param name="Operator">The operator.</param>
/// <param name="Value">The value.</param>
/// <param name="Channel">The consent channel: email or sms.</param>
/// <param name="Purpose">The consent purpose.</param>
public sealed record SegmentFilter(string? Field, string? Operator, JsonElement Value, string? Channel, string? Purpose);
