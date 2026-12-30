// <copyright file="CustomFieldLayoutSectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields;

/// <summary>A section of a tab.</summary>
/// <param name="Key">The key.</param>
/// <param name="Label">The title.</param>
/// <param name="Collapsible">Whether it can be closed.</param>
/// <param name="Collapsed">Whether it starts closed.</param>
/// <param name="Columns">The columns, 1 to 4.</param>
/// <param name="Fields">The field keys in order.</param>
public sealed record CustomFieldLayoutSectionDto(string Key, string? Label, bool Collapsible, bool Collapsed, int Columns, IReadOnlyList<string> Fields);
