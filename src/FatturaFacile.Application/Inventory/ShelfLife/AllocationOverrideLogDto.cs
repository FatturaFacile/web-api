// <copyright file="AllocationOverrideLogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// One override of the FEFO sequence or of a minimum residual shelf life, with the names of what it refers to.
/// </summary>
/// <param name="Id">The record.</param>
/// <param name="AuthorizedAt">When the override was authorised.</param>
/// <param name="SalesOrderId">The sales order.</param>
/// <param name="SalesOrderLineId">The sales order line.</param>
/// <param name="PickListId">The pick list.</param>
/// <param name="PickListNumber">The number of the pick list.</param>
/// <param name="PickLineId">The pick line.</param>
/// <param name="StockItemId">The item.</param>
/// <param name="Sku">The SKU of the item.</param>
/// <param name="ItemName">The name of the item.</param>
/// <param name="SelectedLotId">The lot that was picked.</param>
/// <param name="SelectedLotNumber">The number of the lot that was picked.</param>
/// <param name="RecommendedFefoLotId">The lot the FEFO sequence recommended.</param>
/// <param name="RecommendedLotNumber">The number of the lot the FEFO sequence recommended.</param>
/// <param name="ViolationType">The kind of rule that was overridden.</param>
/// <param name="EnforcementMode">The enforcement mode of the rule.</param>
/// <param name="OverrideReasonCode">The reason code.</param>
/// <param name="JustificationNotes">The justification.</param>
/// <param name="CalculatedResidualDays">The residual days of the lot.</param>
/// <param name="CalculatedResidualPercent">The residual percent of the lot.</param>
/// <param name="RequiredResidualDays">The residual days required.</param>
/// <param name="RequiredResidualPercent">The residual percent required.</param>
/// <param name="ResidualPercentDelta">The residual percent of the lot less the one required.</param>
/// <param name="RequestedByUserId">The user that asked for the override.</param>
/// <param name="RequestedByName">The name of the user that asked.</param>
/// <param name="AuthorizedByUserId">The user that authorised the override.</param>
/// <param name="AuthorizedByName">The name of the user that authorised.</param>
/// <param name="IpAddress">The address the authorisation came from.</param>
public sealed record AllocationOverrideLogDto(
    Guid Id,
    DateTime AuthorizedAt,
    Guid? SalesOrderId,
    Guid? SalesOrderLineId,
    Guid? PickListId,
    string? PickListNumber,
    Guid? PickLineId,
    Guid? StockItemId,
    string? Sku,
    string? ItemName,
    Guid? SelectedLotId,
    string? SelectedLotNumber,
    Guid? RecommendedFefoLotId,
    string? RecommendedLotNumber,
    string ViolationType,
    string EnforcementMode,
    string OverrideReasonCode,
    string JustificationNotes,
    int? CalculatedResidualDays,
    decimal? CalculatedResidualPercent,
    int? RequiredResidualDays,
    decimal? RequiredResidualPercent,
    decimal? ResidualPercentDelta,
    Guid? RequestedByUserId,
    string? RequestedByName,
    Guid AuthorizedByUserId,
    string? AuthorizedByName,
    string? IpAddress);
