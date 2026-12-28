// <copyright file="RetailChannelEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>A channel event.</summary>
/// <param name="Id">The cursor position.</param>
/// <param name="Type">The kind.</param>
/// <param name="Channel">The channel that caused it.</param>
/// <param name="Payload">The data.</param>
/// <param name="OccurredAt">When it happened (UTC).</param>
public sealed record RetailChannelEventDto(int Id, string Type, string Channel, JsonElement Payload, DateTime OccurredAt);
