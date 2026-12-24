// <copyright file="CustomsMasterRecordDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs;

/// <summary>A row of a customs code table.</summary>
public sealed class CustomsMasterRecordDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the tariff number of a statistical key.</summary>
    public string? TariffCode { get; init; }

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

    /// <summary>Gets a value indicating whether the code can be used.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets where the row comes from.</summary>
    public string? Source { get; init; }

    /// <summary>Gets a value indicating whether the row is shared by every company and read-only.</summary>
    public bool IsGeneric { get; init; }
}
