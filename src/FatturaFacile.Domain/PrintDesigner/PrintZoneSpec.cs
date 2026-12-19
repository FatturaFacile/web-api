// <copyright file="PrintZoneSpec.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>A protected regulatory zone of a template as the compliance strategies and the render engine see it.</summary>
/// <param name="Type">The zone type, see <see cref="PrintZoneTypes"/>.</param>
/// <param name="EnforcedFont">The font the zone enforces.</param>
/// <param name="PerforationScissorsLine">Whether the scissors line of the perforation is printed.</param>
/// <param name="Locked">Whether the zone is locked.</param>
public sealed record PrintZoneSpec(string Type, string EnforcedFont = PrintZoneTypes.DefaultFont, bool PerforationScissorsLine = true, bool Locked = true);
