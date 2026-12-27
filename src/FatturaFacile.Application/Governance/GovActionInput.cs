// <copyright file="GovActionInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Governance;

/// <summary>The fields of a remediation action; only the fields sent are changed by an update.</summary>
public sealed class GovActionInput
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

    /// <summary>Gets or sets the owner.</summary>
    public Guid? OwnerId
    {
        get;
        set => (field, OwnerIdSent) = (value, true);
    }

    /// <summary>Gets or sets the due date.</summary>
    public DateOnly? DueDate
    {
        get;
        set => (field, DueDateSent) = (value, true);
    }

    /// <summary>Gets a value indicating whether the title was sent.</summary>
    [JsonIgnore]
    public bool TitleSent { get; private set; }

    /// <summary>Gets a value indicating whether the description was sent.</summary>
    [JsonIgnore]
    public bool DescriptionSent { get; private set; }

    /// <summary>Gets a value indicating whether the owner was sent.</summary>
    [JsonIgnore]
    public bool OwnerIdSent { get; private set; }

    /// <summary>Gets a value indicating whether the due date was sent.</summary>
    [JsonIgnore]
    public bool DueDateSent { get; private set; }
}
