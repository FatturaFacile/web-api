// <copyright file="PrintZoneInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>A protected zone as the designer sends it.</summary>
/// <param name="ZoneType">The zone type.</param>
/// <param name="PerforationScissorsLineEnabled">Whether the scissors line is printed; defaults to true.</param>
/// <param name="EnforcedFontFamily">The font the zone enforces; defaults to Liberation Sans.</param>
/// <param name="IsLocked">Whether the zone is locked; defaults to true.</param>
public sealed record PrintZoneInput(string? ZoneType, bool? PerforationScissorsLineEnabled, string? EnforcedFontFamily, bool? IsLocked);
