// <copyright file="PrivacySubprocessorDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Compliance.Subprocessors;

/// <summary>
/// A subprocessor as exposed by the API.
/// </summary>
/// <param name="Id">The subprocessor identifier.</param>
/// <param name="TenantId">The owning tenant.</param>
/// <param name="Name">The name.</param>
/// <param name="ServiceType">The kind of service.</param>
/// <param name="CountryCode">The ISO country code.</param>
/// <param name="IsAdequateCountryNlpd">Whether the country is adequate for the Swiss nLPD.</param>
/// <param name="SafeguardMechanism">The safeguard mechanism of the transfer.</param>
/// <param name="DpaSignedAt">The date the data processing agreement was signed.</param>
/// <param name="IsActive">Whether the subprocessor is in use.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="UpdatedBy">The last updating user.</param>
public sealed record PrivacySubprocessorDto(
    Guid Id,
    Guid? TenantId,
    string Name,
    string ServiceType,
    string CountryCode,
    bool IsAdequateCountryNlpd,
    string? SafeguardMechanism,
    DateOnly? DpaSignedAt,
    bool IsActive,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    Guid? CreatedBy,
    Guid? UpdatedBy);
