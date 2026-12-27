// <copyright file="AlertChannelDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>Where an alert is sent.</summary>
public sealed record AlertChannelDto
{
    /// <summary>Gets the type: "webhook", "slack" or "teams".</summary>
    public string? Type { get; init; }

    /// <summary>Gets the HTTPS address.</summary>
    public string? Target { get; init; }
}
