// <copyright file="LabelLayoutResolution.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Labels;

/// <summary>
/// The sheet geometry a print request resolved to, or the reasons it could not be resolved.
/// </summary>
/// <param name="Config">The geometry including the start offset; <see langword="null"/> when no geometry could be found.</param>
/// <param name="PresetDefaults">The content defaults of the preset that was used.</param>
/// <param name="Failures">The failures as (field, message) pairs; empty when the request is usable.</param>
public sealed record LabelLayoutResolution(LabelSheetConfig? Config, LabelContentOptionsInput? PresetDefaults, IReadOnlyList<KeyValuePair<string, string>> Failures);
