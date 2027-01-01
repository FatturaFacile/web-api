// <copyright file="DocumentRequirementInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// The body of a requirement. A property that is left out keeps its value; the optional ones are cleared when they are
/// sent as null, so the reader remembers which of them arrived.
/// </summary>
public sealed record DocumentRequirementInput
{
    /// <summary>Gets the code.</summary>
    public string? Code { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the country; null applies to every country.</summary>
    public string? Country
    {
        get;
        init => (field, HasCountry) = (value, true);
    }

    /// <summary>Gets a value indicating whether mandatory.</summary>
    public bool? IsMandatory { get; init; }

    /// <summary>Gets a value indicating whether it expires.</summary>
    public bool? RequiresExpiry { get; init; }

    /// <summary>Gets the validity in days.</summary>
    public int? ValidityDays
    {
        get;
        init => (field, HasValidityDays) = (value, true);
    }

    /// <summary>Gets the alert lead.</summary>
    public int? AlertDays { get; init; }

    /// <summary>Gets a value indicating whether active.</summary>
    public bool? IsActive { get; init; }

    /// <summary>Gets the position.</summary>
    public int? SortOrder { get; init; }

    /// <summary>Gets the criticality.</summary>
    public string? Criticality { get; init; }

    /// <summary>Gets the category.</summary>
    public Guid? SupplierCategoryId
    {
        get;
        init => (field, HasSupplierCategoryId) = (value, true);
    }

    /// <summary>Gets the legal reference.</summary>
    public string? LegalReference
    {
        get;
        init => (field, HasLegalReference) = (value, true);
    }

    /// <summary>Gets the authority.</summary>
    public string? IssuingAuthority
    {
        get;
        init => (field, HasIssuingAuthority) = (value, true);
    }

    /// <summary>Gets a value indicating whether the country was sent.</summary>
    [JsonIgnore]
    public bool HasCountry { get; private init; }

    /// <summary>Gets a value indicating whether the validity was sent.</summary>
    [JsonIgnore]
    public bool HasValidityDays { get; private init; }

    /// <summary>Gets a value indicating whether the category was sent.</summary>
    [JsonIgnore]
    public bool HasSupplierCategoryId { get; private init; }

    /// <summary>Gets a value indicating whether the legal reference was sent.</summary>
    [JsonIgnore]
    public bool HasLegalReference { get; private init; }

    /// <summary>Gets a value indicating whether the authority was sent.</summary>
    [JsonIgnore]
    public bool HasIssuingAuthority { get; private init; }
}
