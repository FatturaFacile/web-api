// <copyright file="SupplyLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MrpPlanning.Engine;

/// <summary>A dated open receipt.</summary>
/// <param name="Type">The supply type.</param>
/// <param name="Reference">The open document line.</param>
/// <param name="ItemId">The item.</param>
/// <param name="Date">The day.</param>
/// <param name="Quantity">The quantity.</param>
public sealed record SupplyLine(
    string Type,
    string Reference,
    Guid ItemId,
    DateOnly Date,
    decimal Quantity);
