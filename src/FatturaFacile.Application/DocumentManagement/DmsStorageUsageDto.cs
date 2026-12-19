// <copyright file="DmsStorageUsageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>The storage quota of a company and what the vault takes.</summary>
public sealed record DmsStorageUsageDto
{
    /// <summary>Gets the quota in force, in bytes.</summary>
    public long QuotaBytes { get; init; }

    /// <summary>Gets the bytes the files of the company take in the vault.</summary>
    public long UsedBytes { get; init; }

    /// <summary>Gets the bytes still free; never below zero.</summary>
    public long AvailableBytes { get; init; }

    /// <summary>Gets the share of the quota in use, as a percentage with two decimals; 100 when the quota is zero.</summary>
    public decimal UsedPercent { get; init; }

    /// <summary>Gets a value indicating whether the quota is the default of the platform.</summary>
    public bool IsDefaultQuota { get; init; }
}
