// <copyright file="HcmExpiringDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Hcm;

/// <summary>What expires within the window of the dashboard.</summary>
public sealed record HcmExpiringDto
{
    /// <summary>Gets the contracts that end.</summary>
    public HcmExpiryListDto Contracts { get; init; } = HcmExpiryListDto.Empty;

    /// <summary>Gets the probations that end.</summary>
    public HcmExpiryListDto Probations { get; init; } = HcmExpiryListDto.Empty;

    /// <summary>Gets the work permits that expire or have expired.</summary>
    public HcmExpiryListDto WorkPermits { get; init; } = HcmExpiryListDto.Empty;

    /// <summary>Gets the certificates that expire.</summary>
    public HcmExpiryListDto SafetyCertificates { get; init; } = HcmExpiryListDto.Empty;

    /// <summary>Gets the protective equipment to replace (the safety module is not migrated yet, so it is empty).</summary>
    public HcmExpiryListDto PpeReplacements { get; init; } = HcmExpiryListDto.Empty;

    /// <summary>Gets the medical visits that fall due (the safety module is not migrated yet, so it is empty).</summary>
    public HcmExpiryListDto MedicalVisits { get; init; } = HcmExpiryListDto.Empty;
}
