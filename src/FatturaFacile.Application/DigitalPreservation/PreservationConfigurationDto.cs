// <copyright file="PreservationConfigurationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>The digital preservation configuration of a company. The credentials are never returned, only whether they are set.</summary>
/// <param name="Jurisdiction">The regime: it, ch or both.</param>
/// <param name="Provider">The conservator.</param>
/// <param name="HasCredentials">Whether the credentials of the conservator are set.</param>
/// <param name="PreservationOfficerName">The name of the preservation officer.</param>
/// <param name="PreservationOfficerTaxCode">The tax code of the preservation officer.</param>
/// <param name="TsaUrl">The address of the time stamp authority.</param>
/// <param name="HasTsaCredentials">Whether the credentials of the time stamp authority are set.</param>
/// <param name="AutoSealFrequency">How often the batches are sealed.</param>
/// <param name="DefaultRetentionYears">The years a batch is kept by default.</param>
/// <param name="IsActive">Whether the digital preservation is active.</param>
public sealed record PreservationConfigurationDto(
    string Jurisdiction,
    string Provider,
    bool HasCredentials,
    string? PreservationOfficerName,
    string? PreservationOfficerTaxCode,
    string? TsaUrl,
    bool HasTsaCredentials,
    string AutoSealFrequency,
    int DefaultRetentionYears,
    bool IsActive);
