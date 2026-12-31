// <copyright file="PlafondDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// The guarantee of one authorization.
/// </summary>
/// <param name="AuthorizationId">The authorization.</param>
/// <param name="AuthorizationCode">Its code.</param>
/// <param name="RegimeType">Its regime.</param>
/// <param name="Currency">The currency.</param>
/// <param name="CguGuaranteeReference">The guarantee reference.</param>
/// <param name="Ceiling">The ceiling.</param>
/// <param name="Utilized">In use.</param>
/// <param name="Available">Available.</param>
/// <param name="UtilizationPercent">Share in use.</param>
/// <param name="IsActive">Whether active.</param>
public sealed record PlafondDto(
    Guid AuthorizationId,
    string AuthorizationCode,
    string RegimeType,
    string Currency,
    string? CguGuaranteeReference,
    [property: FixedScaleDecimal(2)] decimal Ceiling,
    [property: FixedScaleDecimal(2)] decimal Utilized,
    [property: FixedScaleDecimal(2)] decimal Available,
    decimal UtilizationPercent,
    bool IsActive);
