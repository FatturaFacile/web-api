// <copyright file="ListGroupChartPresetsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Reads the group chart of accounts.</summary>
/// <param name="Standard">The standard; all of them when empty.</param>
public sealed record ListGroupChartPresetsQuery(string? Standard)
    : IQuery<IReadOnlyList<GroupChartPresetDto>>;
