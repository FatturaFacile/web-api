// <copyright file="AssetHistoryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>The latest transfers, valuations, improvements and disposals of an asset, at most 100 of each (Laravel "FixedAssetController::history").</summary>
public sealed record AssetHistoryDto
{
    /// <summary>Gets the transfers, latest first.</summary>
    public IReadOnlyList<AssetTransferDto> Transfers { get; init; } = [];

    /// <summary>Gets the valuations, latest first.</summary>
    public IReadOnlyList<AssetValuationDto> Valuations { get; init; } = [];

    /// <summary>Gets the improvements, latest first.</summary>
    public IReadOnlyList<AssetImprovementDto> Improvements { get; init; } = [];

    /// <summary>Gets the disposals, latest first.</summary>
    public IReadOnlyList<AssetDisposalDto> Disposals { get; init; } = [];
}
