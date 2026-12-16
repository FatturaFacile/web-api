// <copyright file="LiquidityAlertDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.LiquidityPlanning.Alerts;

/// <summary>A liquidity early-warning alert; the texts are translation keys plus the params that fill them (Laravel "AlertService::present").</summary>
public sealed record LiquidityAlertDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the type of condition.</summary>
    public string Type { get; init; } = string.Empty;

    /// <summary>Gets the severity: info, warning or critical.</summary>
    public string Severity { get; init; } = string.Empty;

    /// <summary>Gets the status: open, acknowledged or resolved.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the translation key of the title.</summary>
    public string TitleKey { get; init; } = string.Empty;

    /// <summary>Gets the translation key of the message.</summary>
    public string MessageKey { get; init; } = string.Empty;

    /// <summary>Gets the values that fill the message.</summary>
    public IReadOnlyDictionary<string, JsonElement> Params { get; init; } = new Dictionary<string, JsonElement>(StringComparer.Ordinal);

    /// <summary>Gets when the condition was detected.</summary>
    public DateTime DetectedAt { get; init; }

    /// <summary>Gets when a user took charge of the alert.</summary>
    public DateTime? AcknowledgedAt { get; init; }

    /// <summary>Gets when the alert was resolved.</summary>
    public DateTime? ResolvedAt { get; init; }

    /// <summary>Gets when the notifications were last sent.</summary>
    public DateTime? LastNotifiedAt { get; init; }
}
