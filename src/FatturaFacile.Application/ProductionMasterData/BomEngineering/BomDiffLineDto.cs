// <copyright file="BomDiffLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>A component present in only one of the compared revisions.</summary>
public sealed record BomDiffLineDto
{
    /// <summary>Gets the component.</summary>
    public Guid ComponentItemId { get; init; }

    /// <summary>Gets the component code.</summary>
    public string ComponentItemCode { get; init; } = string.Empty;

    /// <summary>Gets the quantity.</summary>
    public decimal QuantityPer { get; init; }

    /// <summary>Gets the scrap percentage.</summary>
    public decimal ScrapPercentage { get; init; }

    /// <summary>Gets the yield percentage.</summary>
    public decimal YieldPercentage { get; init; }

    /// <summary>Gets the setup waste.</summary>
    public decimal FixedScrapQuantity { get; init; }

    /// <summary>Gets a value indicating whether the line is a phantom.</summary>
    public bool IsPhantom { get; init; }

    /// <summary>Gets the issue method.</summary>
    public string IssueMethod { get; init; } = string.Empty;

    /// <summary>Gets the routing operation.</summary>
    public int? OperationSequence { get; init; }

    /// <summary>Gets the sequence.</summary>
    public int Sequence { get; init; }
}
