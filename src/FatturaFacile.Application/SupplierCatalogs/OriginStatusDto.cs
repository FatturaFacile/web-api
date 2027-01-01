// <copyright file="OriginStatusDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>A declared origin.</summary>
/// <param name="Id">The id.</param>
/// <param name="SupplierId">The supplier id.</param>
/// <param name="ItemId">The item id.</param>
/// <param name="OriginCountry">The origin country.</param>
/// <param name="PreferentialStatus">The preferential status.</param>
/// <param name="AgreementCode">The agreement code.</param>
/// <param name="HsCode">The hs code.</param>
/// <param name="DutyRatePercent">The duty rate percent.</param>
/// <param name="PreferentialDutyRatePercent">The preferential duty rate percent.</param>
/// <param name="ValidFrom">The valid from.</param>
/// <param name="ValidUntil">The valid until.</param>
/// <param name="Notes">The notes.</param>
/// <param name="CreatedAt">The created at.</param>
public sealed record OriginStatusDto(
    Guid Id,
    Guid SupplierId,
    Guid? ItemId,
    string OriginCountry,
    string PreferentialStatus,
    string? AgreementCode,
    string? HsCode,
    decimal? DutyRatePercent,
    decimal? PreferentialDutyRatePercent,
    DateOnly? ValidFrom,
    DateOnly? ValidUntil,
    string? Notes,
    DateTime? CreatedAt);
