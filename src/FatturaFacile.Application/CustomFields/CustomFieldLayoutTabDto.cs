// <copyright file="CustomFieldLayoutTabDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields;

/// <summary>A tab of a form.</summary>
/// <param name="Key">The key.</param>
/// <param name="Label">The title.</param>
/// <param name="Sections">The sections.</param>
public sealed record CustomFieldLayoutTabDto(string Key, string Label, IReadOnlyList<CustomFieldLayoutSectionDto> Sections);
