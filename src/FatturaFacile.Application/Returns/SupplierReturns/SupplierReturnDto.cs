// <copyright file="SupplierReturnDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.SupplierReturns;

/// <summary>
/// A return to the supplier with its lines, the name of its supplier and the moves its status allows (Laravel "SupplierReturnResource").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="ReturnNumber">The return number.</param>
/// <param name="Status">The status.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="SupplierName">The name of the supplier.</param>
/// <param name="WarehouseId">The warehouse the goods leave.</param>
/// <param name="RmaId">The return authorisation the goods came back with.</param>
/// <param name="ReasonCode">The reason code.</param>
/// <param name="Carrier">The carrier.</param>
/// <param name="TrackingNumber">The tracking number.</param>
/// <param name="Currency">The currency.</param>
/// <param name="CreditExpected">The credit the supplier is expected to grant.</param>
/// <param name="CreditReceived">The credit the supplier granted.</param>
/// <param name="ShippedAt">When the goods shipped.</param>
/// <param name="CreditedAt">When the credit was recorded.</param>
/// <param name="ClosedAt">When the case was closed.</param>
/// <param name="CancelledAt">When the return was cancelled.</param>
/// <param name="Notes">The notes.</param>
/// <param name="AllowedTransitions">The statuses the return can move to.</param>
/// <param name="Lines">The lines.</param>
/// <param name="CreatedAt">When the record was created.</param>
/// <param name="UpdatedAt">When the record was last changed.</param>
public sealed record SupplierReturnDto(
    Guid Id,
    string ReturnNumber,
    string Status,
    Guid SupplierId,
    string? SupplierName,
    Guid? WarehouseId,
    Guid? RmaId,
    string? ReasonCode,
    string? Carrier,
    string? TrackingNumber,
    string Currency,
    decimal CreditExpected,
    decimal? CreditReceived,
    DateTime? ShippedAt,
    DateTime? CreditedAt,
    DateTime? ClosedAt,
    DateTime? CancelledAt,
    string? Notes,
    IReadOnlyList<string> AllowedTransitions,
    IReadOnlyList<SupplierReturnLineDto> Lines,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
