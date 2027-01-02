// <copyright file="ReceivingNoticeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// The header of a notice being received.
/// </summary>
/// <param name="Id">The notice.</param>
/// <param name="AsnNumber">The number.</param>
/// <param name="Status">The status.</param>
/// <param name="SupplierDdtNumber">The delivery note number.</param>
/// <param name="SupplierDdtDate">The delivery note date.</param>
/// <param name="ExpectedArrivalDate">The expected arrival.</param>
/// <param name="CarrierName">The carrier.</param>
/// <param name="TrackingNumber">The tracking number.</param>
public sealed record ReceivingNoticeDto(
    Guid Id,
    string AsnNumber,
    string Status,
    string SupplierDdtNumber,
    DateOnly? SupplierDdtDate,
    DateOnly? ExpectedArrivalDate,
    string? CarrierName,
    string? TrackingNumber);
