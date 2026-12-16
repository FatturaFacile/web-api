// <copyright file="ConsumedPartLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>A part noted at completion, without stock movement.</summary>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity, if given.</param>
public sealed record ConsumedPartLine(string? Description, decimal? Quantity);
