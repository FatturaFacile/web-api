// <copyright file="MrpRequirement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>A demand of an item on a day.</summary>
/// <param name="Date">The day.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="Type">The kind of demand.</param>
/// <param name="ReferenceId">The demanding record.</param>
public sealed record MrpRequirement(DateOnly Date, decimal Quantity, string Type, Guid? ReferenceId);
