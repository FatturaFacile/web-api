// <copyright file="BomImportRowInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>A row of an imported bill of materials.</summary>
public sealed record BomImportRowInput
{
    /// <summary>Gets the component code.</summary>
    public Optional<string?> ItemCode { get; init; }

    /// <summary>Gets the quantity, as written in the file.</summary>
    public Optional<string?> QuantityPer { get; init; }

    /// <summary>Gets the unit of measure.</summary>
    public Optional<string?> Uom { get; init; }

    /// <summary>Gets the scrap percentage.</summary>
    public Optional<decimal?> ScrapPercentage { get; init; }

    /// <summary>Gets the yield percentage.</summary>
    public Optional<decimal?> YieldPercentage { get; init; }

    /// <summary>Gets the setup waste.</summary>
    public Optional<decimal?> FixedScrapQuantity { get; init; }

    /// <summary>Gets the routing operation.</summary>
    public Optional<int?> OperationSequence { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
