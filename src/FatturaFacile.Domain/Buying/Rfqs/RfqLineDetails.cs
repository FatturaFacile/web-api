// <copyright file="RfqLineDetails.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Buying.Rfqs;

/// <summary>
/// The optional details of an RFQ line.
/// </summary>
/// <param name="RequisitionLineId">The source requisition line.</param>
/// <param name="ItemId">The item.</param>
/// <param name="CustomItemCode">The custom item code.</param>
/// <param name="Sku">The internal SKU.</param>
/// <param name="Specifications">The technical specifications.</param>
/// <param name="Uom">The unit of measure.</param>
/// <param name="TargetUnitPrice">The target unit price.</param>
/// <param name="RequiredBy">The requested delivery date.</param>
public sealed record RfqLineDetails(
    Guid? RequisitionLineId,
    Guid? ItemId,
    string? CustomItemCode,
    string? Sku,
    string? Specifications,
    string Uom,
    decimal? TargetUnitPrice,
    DateOnly? RequiredBy);
