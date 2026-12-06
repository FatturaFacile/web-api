// <copyright file="QuotableLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// A requisition line that still has quantity to put out to tender (Laravel "getQuotableLines").
/// </summary>
/// <param name="Id">The requisition line.</param>
/// <param name="PurchaseRequisitionId">The requisition.</param>
/// <param name="RequisitionNumber">The requisition number.</param>
/// <param name="Currency">The requisition currency.</param>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="InternalSku">The internal SKU of the catalogue entry.</param>
/// <param name="Description">The description.</param>
/// <param name="RemainingQuantity">The quantity not yet quoted, ordered or converted.</param>
/// <param name="Uom">The unit of measure.</param>
/// <param name="EstimatedUnitPrice">The estimated unit price.</param>
/// <param name="RequiredByDate">The requested delivery day.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat projection of a requisition line.")]
public sealed record QuotableLine(
    Guid Id,
    Guid PurchaseRequisitionId,
    string RequisitionNumber,
    string Currency,
    Guid? CostCenterId,
    string? InternalSku,
    string Description,
    decimal RemainingQuantity,
    string Uom,
    decimal EstimatedUnitPrice,
    DateOnly? RequiredByDate);
