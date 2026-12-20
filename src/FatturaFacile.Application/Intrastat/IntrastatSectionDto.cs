// <copyright file="IntrastatSectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intrastat;

/// <summary>The count and total of a section of an INTRASTAT declaration.</summary>
/// <param name="Section">The section (1-4).</param>
/// <param name="Count">The lines of the section.</param>
/// <param name="TotalEur">The total in euro; the lines of a negative correction of section 2 are subtracted.</param>
public sealed record IntrastatSectionDto(int Section, int Count, long TotalEur);
