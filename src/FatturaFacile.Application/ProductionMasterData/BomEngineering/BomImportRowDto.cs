// <copyright file="BomImportRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>The outcome of a row.</summary>
/// <param name="Line">The one-based row number.</param>
/// <param name="ItemCode">The component code.</param>
/// <param name="Status">"ok" or "error".</param>
/// <param name="Errors">The problem codes.</param>
public sealed record BomImportRowDto(int Line, string ItemCode, string Status, IReadOnlyList<string> Errors);
