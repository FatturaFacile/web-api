// <copyright file="BiQueryColumnDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>A column of a query result.</summary>
/// <param name="Key">The key of the cells.</param>
/// <param name="Label">The localized name.</param>
/// <param name="Kind">dimension, measure or comparison.</param>
/// <param name="Type">The type of a dimension.</param>
/// <param name="Granularity">The granularity of a date dimension.</param>
/// <param name="Unit">The unit of a figure.</param>
/// <param name="Calculated">Whether the figure is a calculated measure.</param>
public sealed record BiQueryColumnDto(
    string Key,
    string Label,
    string Kind,
    string? Type = null,
    string? Granularity = null,
    string? Unit = null,
    bool? Calculated = null);
