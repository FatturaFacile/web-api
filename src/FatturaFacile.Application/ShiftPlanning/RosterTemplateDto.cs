// <copyright file="RosterTemplateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>A reusable shift of the roster scheduler.</summary>
public sealed record RosterTemplateDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name per language.</summary>
    public IReadOnlyDictionary<string, string> Name { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets the local start (HH:mm).</summary>
    public string StartTime { get; init; } = string.Empty;

    /// <summary>Gets the local end (HH:mm).</summary>
    public string EndTime { get; init; } = string.Empty;

    /// <summary>Gets the unpaid break in minutes.</summary>
    public int BreakMinutes { get; init; }

    /// <summary>Gets the display color.</summary>
    public string ColorHex { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the night surcharge applies.</summary>
    public bool NightSurchargeApplicable { get; init; }

    /// <summary>Gets a value indicating whether the shift is an on-call duty.</summary>
    public bool IsOnCall { get; init; }

    /// <summary>Gets a value indicating whether the template can be used for new shifts.</summary>
    public bool IsActive { get; init; }
}
