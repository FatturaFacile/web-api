// <copyright file="MrpBomLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MrpPlanning.Engine;

/// <summary>A component of an item, per parent unit, with phantoms collapsed.</summary>
/// <param name="ChildItemId">The component.</param>
/// <param name="QuantityPer">The quantity per parent unit.</param>
/// <param name="ScrapPercentage">The line scrap.</param>
public sealed record MrpBomLine(
    Guid ChildItemId,
    decimal QuantityPer,
    decimal ScrapPercentage);
