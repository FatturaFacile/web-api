// <copyright file="SelfBillingRunLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>A line of a run.</summary>
/// <param name="LineNumber">The line number.</param>
/// <param name="SourceKind">The source kind.</param>
/// <param name="SourceId">The source id.</param>
/// <param name="SourceReference">The source reference.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="Uom">The uom.</param>
/// <param name="UnitPrice">The unit price.</param>
/// <param name="NetAmount">The net amount.</param>
/// <param name="VatRate">The vat rate.</param>
/// <param name="VatNature">The vat nature.</param>
/// <param name="PerformanceDate">The performance date.</param>
public sealed record SelfBillingRunLineDto(int LineNumber, string SourceKind, Guid SourceId, string? SourceReference, string Description, string Quantity, string? Uom, string UnitPrice, string NetAmount, string VatRate, string? VatNature, DateOnly PerformanceDate);
