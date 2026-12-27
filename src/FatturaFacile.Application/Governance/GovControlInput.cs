// <copyright file="GovControlInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Governance;

/// <summary>A control of the library, on creation or change.</summary>
public sealed class GovControlInput
{
    /// <summary>Gets or sets the title.</summary>
    public string? Title
    {
        get;
        set => (field, TitleSent) = (value, true);
    }

    /// <summary>Gets or sets the description.</summary>
    public string? Description
    {
        get;
        set => (field, DescriptionSent) = (value, true);
    }

    /// <summary>Gets or sets the type.</summary>
    public string? ControlType
    {
        get;
        set => (field, ControlTypeSent) = (value, true);
    }

    /// <summary>Gets or sets the frequency.</summary>
    public string? Frequency
    {
        get;
        set => (field, FrequencySent) = (value, true);
    }

    /// <summary>Gets or sets the framework reference.</summary>
    public string? FrameworkReference
    {
        get;
        set => (field, FrameworkReferenceSent) = (value, true);
    }

    /// <summary>Gets or sets the owner.</summary>
    public Guid? OwnerId
    {
        get;
        set => (field, OwnerIdSent) = (value, true);
    }

    /// <summary>Gets or sets the status.</summary>
    public string? Status
    {
        get;
        set => (field, StatusSent) = (value, true);
    }

    /// <summary>Gets a value indicating whether the title was sent.</summary>
    [JsonIgnore]
    public bool TitleSent { get; private set; }

    /// <summary>Gets a value indicating whether the description was sent.</summary>
    [JsonIgnore]
    public bool DescriptionSent { get; private set; }

    /// <summary>Gets a value indicating whether the type was sent.</summary>
    [JsonIgnore]
    public bool ControlTypeSent { get; private set; }

    /// <summary>Gets a value indicating whether the frequency was sent.</summary>
    [JsonIgnore]
    public bool FrequencySent { get; private set; }

    /// <summary>Gets a value indicating whether the framework reference was sent.</summary>
    [JsonIgnore]
    public bool FrameworkReferenceSent { get; private set; }

    /// <summary>Gets a value indicating whether the owner was sent.</summary>
    [JsonIgnore]
    public bool OwnerIdSent { get; private set; }

    /// <summary>Gets a value indicating whether the status was sent.</summary>
    [JsonIgnore]
    public bool StatusSent { get; private set; }
}
