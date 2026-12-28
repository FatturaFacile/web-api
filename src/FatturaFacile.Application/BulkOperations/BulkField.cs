// <copyright file="BulkField.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>One field of a bulk entity.</summary>
/// <param name="Name">The name in files and requests.</param>
/// <param name="Type">The value type.</param>
public sealed record BulkField(string Name, BulkFieldType Type = BulkFieldType.Text)
{
    /// <summary>Gets a value indicating whether a row needs the field.</summary>
    public bool Required { get; init; }

    /// <summary>Gets the maximum text length.</summary>
    public int? MaxLength { get; init; }

    /// <summary>Gets the example of the template.</summary>
    public string Example { get; init; } = string.Empty;

    /// <summary>Gets the accepted values of a choice.</summary>
    public IReadOnlyList<string> AcceptedValues { get; init; } = [];

    /// <summary>Gets the entity a lookup is resolved against.</summary>
    public string? LookupEntity { get; init; }

    /// <summary>Gets the column a lookup fills.</summary>
    public string? LookupColumn { get; init; }

    /// <summary>Gets a value indicating whether a bulk update may change the field.</summary>
    public bool BulkUpdatable { get; init; }

    /// <summary>Gets a value indicating whether records may be filtered by the field.</summary>
    public bool Filterable { get; init; } = true;

    /// <summary>Gets the value of a new record when the file has none.</summary>
    public string? Default { get; init; }

    /// <summary>Gets the minimum number.</summary>
    public decimal? Min { get; init; }

    /// <summary>Gets the maximum number.</summary>
    public decimal? Max { get; init; }

    /// <summary>Gets the key the value is stored under.</summary>
    public string Column => LookupColumn ?? Name;
}
