// <copyright file="LabelPreset.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Labels;

/// <summary>
/// A named label sheet layout: a factory preset or a custom preset stored by the tenant.
/// </summary>
/// <param name="Key">The preset key.</param>
/// <param name="Name">The display name.</param>
/// <param name="IsSystem">Whether it is a factory preset.</param>
/// <param name="Geometry">The sheet geometry.</param>
/// <param name="Defaults">The content defaults carried by the preset.</param>
public sealed record LabelPreset(string Key, string Name, bool IsSystem, LabelSheetConfig Geometry, LabelContentOptionsInput? Defaults);
