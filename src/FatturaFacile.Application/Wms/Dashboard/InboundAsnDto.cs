// <copyright file="InboundAsnDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// An open advance shipping notice of a supplier.
/// </summary>
/// <param name="Id">The notice.</param>
/// <param name="AsnNumber">The number.</param>
/// <param name="SupplierDdtNumber">The delivery note number of the supplier.</param>
/// <param name="CarrierName">The carrier.</param>
/// <param name="TrackingNumber">The tracking number.</param>
/// <param name="ExpectedArrivalDate">The expected arrival date ("yyyy-MM-dd").</param>
/// <param name="PackagesCount">The number of packages.</param>
/// <param name="Status">The status.</param>
/// <param name="IsOverdue">Whether the notice was expected before today.</param>
public sealed record InboundAsnDto(Guid Id, string AsnNumber, string SupplierDdtNumber, string? CarrierName, string? TrackingNumber, string? ExpectedArrivalDate, int? PackagesCount, string Status, bool IsOverdue);
