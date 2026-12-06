// <copyright file="SrmReceiptsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Srm;

/// <summary>
/// The goods receipt figures of the SRM dashboard.
/// </summary>
/// <param name="PendingInspection">The receipts that wait for the quality inspection.</param>
/// <param name="AwaitingInvoice">The orders with more received than invoiced quantity.</param>
public sealed record SrmReceiptsDto(int PendingInspection, int AwaitingInvoice);
