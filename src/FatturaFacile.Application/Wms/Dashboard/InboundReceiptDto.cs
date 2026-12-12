// <copyright file="InboundReceiptDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// A goods receipt that is not posted yet.
/// </summary>
/// <param name="Id">The receipt.</param>
/// <param name="ReceiptNumber">The number.</param>
/// <param name="Status">The status.</param>
/// <param name="ArrivalDate">The physical arrival date ("yyyy-MM-dd").</param>
/// <param name="PackageCount">The number of packages.</param>
/// <param name="CarrierName">The carrier.</param>
public sealed record InboundReceiptDto(Guid Id, string ReceiptNumber, string Status, string ArrivalDate, int PackageCount, string? CarrierName);
