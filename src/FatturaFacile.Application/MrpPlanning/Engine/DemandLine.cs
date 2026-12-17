// <copyright file="DemandLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MrpPlanning.Engine;

/// <summary>A dated requirement.</summary>
/// <param name="SourceType">The source type.</param>
/// <param name="SourceId">The source.</param>
/// <param name="ItemId">The item.</param>
/// <param name="Date">The day.</param>
/// <param name="Quantity">The quantity.</param>
public sealed record DemandLine(
    string SourceType,
    string SourceId,
    Guid ItemId,
    DateOnly Date,
    decimal Quantity);
