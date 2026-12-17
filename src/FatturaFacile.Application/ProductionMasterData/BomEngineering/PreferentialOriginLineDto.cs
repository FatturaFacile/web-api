// <copyright file="PreferentialOriginLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>A material of the origin test.</summary>
/// <param name="ItemId">The item.</param>
/// <param name="ItemCode">The item code.</param>
/// <param name="Quantity">The quantity, waste included.</param>
/// <param name="UnitCost">The unit cost.</param>
/// <param name="Value">The value.</param>
/// <param name="Originating">Whether the material is originating.</param>
/// <param name="Path">The way down to the material.</param>
public sealed record PreferentialOriginLineDto(Guid ItemId, string ItemCode, decimal Quantity, decimal UnitCost, decimal Value, bool Originating, IReadOnlyList<string> Path);
