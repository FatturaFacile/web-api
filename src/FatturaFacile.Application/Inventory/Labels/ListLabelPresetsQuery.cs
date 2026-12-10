// <copyright file="ListLabelPresetsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Labels;

/// <summary>
/// Lists the factory label presets plus the custom presets of the current tenant.
/// </summary>
public sealed record ListLabelPresetsQuery : IQuery<IReadOnlyList<LabelPresetDto>>;
