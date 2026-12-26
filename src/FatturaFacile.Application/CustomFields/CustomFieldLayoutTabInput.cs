// <copyright file="CustomFieldLayoutTabInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields;

/// <summary>A tab of a layout to save.</summary>
/// <param name="Key">The key.</param>
/// <param name="Label">The title.</param>
/// <param name="Sections">The sections, or <see langword="null"/> when absent.</param>
public sealed record CustomFieldLayoutTabInput(string? Key, string? Label, IReadOnlyList<CustomFieldLayoutSectionInput>? Sections);
