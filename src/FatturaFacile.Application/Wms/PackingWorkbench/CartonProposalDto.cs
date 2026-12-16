// <copyright file="CartonProposalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// One parcel of a cartonization proposal.
/// </summary>
/// <param name="CartonCode">The carton type.</param>
/// <param name="CartonName">The name of the carton type.</param>
/// <param name="LengthCm">The outer length.</param>
/// <param name="WidthCm">The outer width.</param>
/// <param name="HeightCm">The outer height.</param>
/// <param name="TareKg">The weight of the empty carton.</param>
/// <param name="ContentWeightKg">The weight of the content.</param>
/// <param name="GrossWeightKg">The content and the carton.</param>
/// <param name="ContentVolumeCm3">The volume of the content.</param>
/// <param name="FillPercent">How much of the inner volume the content takes.</param>
/// <param name="Items">What goes in.</param>
public sealed record CartonProposalDto(
    string CartonCode,
    string CartonName,
    decimal LengthCm,
    decimal WidthCm,
    decimal HeightCm,
    decimal TareKg,
    decimal ContentWeightKg,
    decimal GrossWeightKg,
    decimal ContentVolumeCm3,
    decimal FillPercent,
    IReadOnlyList<CartonProposalItemDto> Items);
