// <copyright file="PurchaseRequestDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Purchases.Requests;

/// <summary>
/// An internal purchase request as exposed by the API (the stored columns except "deleted_at", with decimals as fixed-scale
/// strings). The "user" relation Laravel loads is not part of the response.
/// </summary>
/// <param name="Id">The request identifier.</param>
/// <param name="TenantId">The owning tenant.</param>
/// <param name="UserId">The requesting user.</param>
/// <param name="RequestNumber">The request number.</param>
/// <param name="Department">The requesting department.</param>
/// <param name="Status">The status of the request.</param>
/// <param name="TotalEstimated">The estimated total.</param>
/// <param name="RequestedDate">The date of the request.</param>
/// <param name="Notes">The notes.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="UpdatedBy">The last updating user.</param>
public sealed record PurchaseRequestDto(
    Guid Id,
    Guid? TenantId,
    Guid UserId,
    string RequestNumber,
    string? Department,
    string Status,
    [property: FixedScaleDecimal(2)] decimal TotalEstimated,
    DateOnly RequestedDate,
    string? Notes,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    Guid? CreatedBy,
    Guid? UpdatedBy);
