// <copyright file="VoucherLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GoodsReceiving.Voucher;

/// <summary>
/// A line of a goods receipt voucher.
/// </summary>
/// <param name="LineNumber">The line number.</param>
/// <param name="Sku">The SKU of the stock item.</param>
/// <param name="Description">The description.</param>
/// <param name="UnitOfMeasure">The unit of measure.</param>
/// <param name="OrderedQuantity">The ordered quantity.</param>
/// <param name="PreviouslyReceivedQuantity">The quantity received before.</param>
/// <param name="ReceivedQuantity">The quantity received now.</param>
/// <param name="AcceptedQuantity">The accepted quantity.</param>
/// <param name="QuarantinedQuantity">The quarantined quantity.</param>
/// <param name="RejectedQuantity">The rejected quantity.</param>
/// <param name="ToleranceStatus">The tolerance outcome.</param>
/// <param name="QualityStatus">The quality state.</param>
/// <param name="IsQuarantined">Whether the goods still wait for the inspection.</param>
/// <param name="DestinationLocation">The code of the destination location.</param>
/// <param name="Tracking">The lot, serial and expiry breakdown.</param>
public sealed record VoucherLineDto(
    int LineNumber,
    string? Sku,
    string? Description,
    string? UnitOfMeasure,
    decimal OrderedQuantity,
    decimal PreviouslyReceivedQuantity,
    decimal ReceivedQuantity,
    decimal AcceptedQuantity,
    decimal QuarantinedQuantity,
    decimal RejectedQuantity,
    string ToleranceStatus,
    string QualityStatus,
    bool IsQuarantined,
    string? DestinationLocation,
    IReadOnlyList<VoucherTrackingDto> Tracking);
