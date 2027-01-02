// <copyright file="SelfBillingSourceItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>One billable source record; amounts are exact decimals.</summary>
/// <param name="Kind">The kind.</param>
/// <param name="SourceId">The source id.</param>
/// <param name="HeaderId">The header id.</param>
/// <param name="Reference">The reference.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="Uom">The uom.</param>
/// <param name="UnitPrice">The unit price.</param>
/// <param name="NetAmount">The net amount.</param>
/// <param name="VatRate">The vat rate.</param>
/// <param name="VatNature">The vat nature.</param>
/// <param name="PerformanceDate">The performance date.</param>
/// <param name="Currency">The currency.</param>
public sealed record SelfBillingSourceItem(string Kind, Guid SourceId, Guid? HeaderId, string? Reference, string Description, decimal Quantity, string? Uom, decimal UnitPrice, decimal NetAmount, decimal VatRate, string? VatNature, DateOnly PerformanceDate, string Currency);
