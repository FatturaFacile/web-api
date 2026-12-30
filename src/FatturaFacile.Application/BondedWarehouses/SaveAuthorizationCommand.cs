// <copyright file="SaveAuthorizationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Registers an authorization, or changes the one named.
/// </summary>
/// <param name="Id">The authorization to change; null to register.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="AuthorizationCode">The code.</param>
/// <param name="CustomsOfficeCode">The customs office.</param>
/// <param name="RegimeType">The regime.</param>
/// <param name="WarehouseSubtype">The subtype.</param>
/// <param name="CguGuaranteeReference">The guarantee reference.</param>
/// <param name="CguMaxCeilingAmount">The ceiling.</param>
/// <param name="Currency">The currency.</param>
/// <param name="AeoCertificateNumber">The AEO certificate.</param>
/// <param name="AeoStatus">The AEO status.</param>
/// <param name="AeoNextAuditDate">The next AEO audit.</param>
/// <param name="ValidFrom">The first day of validity.</param>
/// <param name="ValidTo">The last day of validity.</param>
/// <param name="IsActive">Whether active; unchanged (true on registration) when omitted.</param>
public sealed record SaveAuthorizationCommand(
    Guid? Id,
    Guid? WarehouseId,
    string? AuthorizationCode,
    string? CustomsOfficeCode,
    string? RegimeType,
    string? WarehouseSubtype,
    string? CguGuaranteeReference,
    decimal? CguMaxCeilingAmount,
    string? Currency,
    string? AeoCertificateNumber,
    string? AeoStatus,
    DateOnly? AeoNextAuditDate,
    DateOnly? ValidFrom,
    DateOnly? ValidTo,
    bool? IsActive) : ICommand<AuthorizationDto>;
