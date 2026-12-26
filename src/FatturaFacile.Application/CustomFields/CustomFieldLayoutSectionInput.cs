// <copyright file="CustomFieldLayoutSectionInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields;

/// <summary>A section of a layout to save.</summary>
/// <param name="Key">The key.</param>
/// <param name="Label">The title.</param>
/// <param name="Collapsible">Whether it can be closed.</param>
/// <param name="Collapsed">Whether it starts closed.</param>
/// <param name="Columns">The columns.</param>
/// <param name="Fields">The field keys, or <see langword="null"/> when absent.</param>
public sealed record CustomFieldLayoutSectionInput(string? Key, string? Label, bool? Collapsible, bool? Collapsed, int? Columns, IReadOnlyList<string>? Fields);
