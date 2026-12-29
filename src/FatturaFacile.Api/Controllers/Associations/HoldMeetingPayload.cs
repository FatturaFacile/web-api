// <copyright file="HoldMeetingPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The body that opens a meeting.</summary>
/// <param name="Call">first or second.</param>
public sealed record HoldMeetingPayload([property: JsonPropertyName("call")] string? Call);
