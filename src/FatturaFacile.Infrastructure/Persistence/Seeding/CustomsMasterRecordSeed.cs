// <copyright file="CustomsMasterRecordSeed.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>One row of the embedded file "customs-master-data.json".</summary>
public sealed record CustomsMasterRecordSeed
{
    /// <summary>Gets the code table.</summary>
    public string DataType { get; init; } = string.Empty;

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the German name.</summary>
    public string? NameDe { get; init; }

    /// <summary>Gets the French name.</summary>
    public string? NameFr { get; init; }

    /// <summary>Gets the Italian name.</summary>
    public string? NameIt { get; init; }

    /// <summary>Gets the English name.</summary>
    public string? NameEn { get; init; }

    /// <summary>Gets the first day of validity.</summary>
    public DateOnly? ValidFrom { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public DateOnly? ValidTo { get; init; }
}
