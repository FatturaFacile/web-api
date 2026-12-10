// <copyright file="LabelPresetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Labels;

/// <summary>
/// A label preset as listed by the API.
/// </summary>
/// <param name="Key">The preset key.</param>
/// <param name="Name">The display name.</param>
/// <param name="System">Whether it is a factory preset.</param>
/// <param name="Default">Whether it is the default preset of the tenant.</param>
/// <param name="Geometry">The sheet geometry.</param>
public sealed record LabelPresetDto(string Key, string Name, bool System, bool Default, LabelSheetConfig Geometry);
