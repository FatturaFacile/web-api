// <copyright file="SaveAssociationProcessingActivityPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Associations.Privacy;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>A processing activity as sent; a setter runs only for a property that was sent.</summary>
public sealed class SaveAssociationProcessingActivityPayload
{
    private ProcessingActivityFields _fields = new();

    /// <summary>Gets or sets the name.</summary>
    [JsonPropertyName("name")]
    public string? Name
    {
        get => _fields.Name.Value;
        set => _fields = _fields with { Name = new(value) };
    }

    /// <summary>Gets or sets the description.</summary>
    [JsonPropertyName("description")]
    public string? Description
    {
        get => _fields.Description.Value;
        set => _fields = _fields with { Description = new(value) };
    }

    /// <summary>Gets or sets the data subjects.</summary>
    [JsonPropertyName("data_subjects")]
    public IReadOnlyList<string>? DataSubjects
    {
        get => _fields.DataSubjects.Value;
        set => _fields = _fields with { DataSubjects = new(value) };
    }

    /// <summary>Gets or sets the data categories.</summary>
    [JsonPropertyName("data_categories")]
    public IReadOnlyList<string>? DataCategories
    {
        get => _fields.DataCategories.Value;
        set => _fields = _fields with { DataCategories = new(value) };
    }

    /// <summary>Gets or sets whether special categories are processed.</summary>
    [JsonPropertyName("special_categories")]
    public bool? SpecialCategories
    {
        get => _fields.SpecialCategories.Value;
        set => _fields = _fields with { SpecialCategories = new(value) };
    }

    /// <summary>Gets or sets the purposes.</summary>
    [JsonPropertyName("purposes")]
    public IReadOnlyList<string>? Purposes
    {
        get => _fields.Purposes.Value;
        set => _fields = _fields with { Purposes = new(value) };
    }

    /// <summary>Gets or sets the legal bases.</summary>
    [JsonPropertyName("legal_bases")]
    public IReadOnlyList<string>? LegalBases
    {
        get => _fields.LegalBases.Value;
        set => _fields = _fields with { LegalBases = new(value) };
    }

    /// <summary>Gets or sets how the data are collected.</summary>
    [JsonPropertyName("collection_methods")]
    public IReadOnlyList<string>? CollectionMethods
    {
        get => _fields.CollectionMethods.Value;
        set => _fields = _fields with { CollectionMethods = new(value) };
    }

    /// <summary>Gets or sets where the data are stored.</summary>
    [JsonPropertyName("storage")]
    public string? Storage
    {
        get => _fields.Storage.Value;
        set => _fields = _fields with { Storage = new(value) };
    }

    /// <summary>Gets or sets the retention period.</summary>
    [JsonPropertyName("retention")]
    public string? Retention
    {
        get => _fields.Retention.Value;
        set => _fields = _fields with { Retention = new(value) };
    }

    /// <summary>Gets or sets the recipients.</summary>
    [JsonPropertyName("recipients")]
    public IReadOnlyList<string>? Recipients
    {
        get => _fields.Recipients.Value;
        set => _fields = _fields with { Recipients = new(value) };
    }

    /// <summary>Gets or sets the transfers outside the EU.</summary>
    [JsonPropertyName("transfers_outside_eu")]
    public string? TransfersOutsideEu
    {
        get => _fields.TransfersOutsideEu.Value;
        set => _fields = _fields with { TransfersOutsideEu = new(value) };
    }

    /// <summary>Gets or sets the security measures.</summary>
    [JsonPropertyName("security_measures")]
    public string? SecurityMeasures
    {
        get => _fields.SecurityMeasures.Value;
        set => _fields = _fields with { SecurityMeasures = new(value) };
    }

    /// <summary>Gets or sets what happens at the end.</summary>
    [JsonPropertyName("end_of_processing")]
    public string? EndOfProcessing
    {
        get => _fields.EndOfProcessing.Value;
        set => _fields = _fields with { EndOfProcessing = new(value) };
    }

    /// <summary>Gets the sent fields.</summary>
    /// <returns>The fields.</returns>
    internal ProcessingActivityFields ToFields() => _fields;
}
