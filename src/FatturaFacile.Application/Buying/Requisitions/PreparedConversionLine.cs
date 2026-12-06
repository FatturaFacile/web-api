// <copyright file="PreparedConversionLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// A requisition line ready to become a document line.
/// </summary>
/// <param name="RequisitionId">The requisition.</param>
/// <param name="RequisitionNumber">The requisition number.</param>
/// <param name="RequisitionLineId">The requisition line.</param>
/// <param name="CatalogItemId">The catalog item (the internal SKU of the document line).</param>
/// <param name="SupplierCatalogId">The supplier catalogue entry.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity to convert.</param>
/// <param name="UnitOfMeasure">The unit of measure.</param>
/// <param name="EstimatedUnitPrice">The estimated unit price.</param>
/// <param name="CostCenterId">The cost center of the line, else that of the requisition.</param>
/// <param name="ProjectId">The project of the line, else that of the requisition.</param>
/// <param name="RequestedDeliveryDate">The delivery date of the requisition.</param>
/// <param name="SourceLineIds">The requisition lines the document line stands for (several when consolidated).</param>
public sealed record PreparedConversionLine(
    Guid RequisitionId,
    string RequisitionNumber,
    Guid RequisitionLineId,
    Guid? CatalogItemId,
    Guid? SupplierCatalogId,
    string Description,
    decimal Quantity,
    string UnitOfMeasure,
    decimal EstimatedUnitPrice,
    Guid? CostCenterId,
    Guid? ProjectId,
    DateOnly? RequestedDeliveryDate,
    IReadOnlyList<Guid> SourceLineIds);
