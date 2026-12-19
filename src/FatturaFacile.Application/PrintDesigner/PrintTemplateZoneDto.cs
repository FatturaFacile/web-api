// <copyright file="PrintTemplateZoneDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>A protected regulatory zone of a template.</summary>
public sealed class PrintTemplateZoneDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the zone type.</summary>
    public string ZoneType { get; init; } = string.Empty;

    /// <summary>Gets the locked width, height and anchor.</summary>
    public JsonElement LockedDimensionsMm { get; init; }

    /// <summary>Gets the font the zone enforces.</summary>
    public string EnforcedFontFamily { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the scissors line of the perforation is printed.</summary>
    public bool PerforationScissorsLineEnabled { get; init; }

    /// <summary>Gets a value indicating whether the zone is locked.</summary>
    public bool IsLocked { get; init; }
}
