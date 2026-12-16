// <copyright file="DisposalPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>The preview of a disposal: statutory and tax figures and the proposed ledger lines (Laravel "previewDisposal").</summary>
public sealed record DisposalPreviewDto
{
    /// <summary>Gets the asset.</summary>
    public Guid AssetId { get; init; }

    /// <summary>Gets the asset number.</summary>
    public string AssetNumber { get; init; } = string.Empty;

    /// <summary>Gets the kind of disposal.</summary>
    public string DisposalType { get; init; } = string.Empty;

    /// <summary>Gets the percentage disposed of (four decimals).</summary>
    public string DisposedPercentage { get; init; } = string.Empty;

    /// <summary>Gets the number of the disposal document.</summary>
    public string? DisposalDocumentNumber { get; init; }

    /// <summary>Gets the proceeds.</summary>
    public string ProceedsAmount { get; init; } = string.Empty;

    /// <summary>Gets the costs of the disposal.</summary>
    public string DisposalCosts { get; init; } = string.Empty;

    /// <summary>Gets the proceeds less the costs.</summary>
    public string NetProceeds { get; init; } = string.Empty;

    /// <summary>Gets the figures of the statutory book.</summary>
    public DisposalBookFiguresDto Civil { get; init; } = new();

    /// <summary>Gets the figures of the tax book.</summary>
    public DisposalBookFiguresDto Fiscal { get; init; } = new();

    /// <summary>Gets the lines of the entry the disposal would post.</summary>
    public IReadOnlyList<ProposedGlLineDto> ProposedGlLines { get; init; } = [];
}
