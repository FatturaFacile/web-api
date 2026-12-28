// <copyright file="GovFindingInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Governance;

/// <summary>The fields of a finding; only the fields sent are changed by an update.</summary>
public sealed class GovFindingInput
{
    /// <summary>Gets or sets the source.</summary>
    public string? Source
    {
        get;
        set => (field, SourceSent) = (value, true);
    }

    /// <summary>Gets or sets the audit.</summary>
    public Guid? AuditId
    {
        get;
        set => (field, AuditIdSent) = (value, true);
    }

    /// <summary>Gets or sets the control.</summary>
    public Guid? ControlId
    {
        get;
        set => (field, ControlIdSent) = (value, true);
    }

    /// <summary>Gets or sets the risk.</summary>
    public Guid? RiskId
    {
        get;
        set => (field, RiskIdSent) = (value, true);
    }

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

    /// <summary>Gets or sets the severity.</summary>
    public string? Severity
    {
        get;
        set => (field, SeveritySent) = (value, true);
    }

    /// <summary>Gets or sets the recommendation.</summary>
    public string? Recommendation
    {
        get;
        set => (field, RecommendationSent) = (value, true);
    }

    /// <summary>Gets or sets the owner.</summary>
    public Guid? OwnerId
    {
        get;
        set => (field, OwnerIdSent) = (value, true);
    }

    /// <summary>Gets a value indicating whether the source was sent.</summary>
    [JsonIgnore]
    public bool SourceSent { get; private set; }

    /// <summary>Gets a value indicating whether the audit was sent.</summary>
    [JsonIgnore]
    public bool AuditIdSent { get; private set; }

    /// <summary>Gets a value indicating whether the control was sent.</summary>
    [JsonIgnore]
    public bool ControlIdSent { get; private set; }

    /// <summary>Gets a value indicating whether the risk was sent.</summary>
    [JsonIgnore]
    public bool RiskIdSent { get; private set; }

    /// <summary>Gets a value indicating whether the title was sent.</summary>
    [JsonIgnore]
    public bool TitleSent { get; private set; }

    /// <summary>Gets a value indicating whether the description was sent.</summary>
    [JsonIgnore]
    public bool DescriptionSent { get; private set; }

    /// <summary>Gets a value indicating whether the severity was sent.</summary>
    [JsonIgnore]
    public bool SeveritySent { get; private set; }

    /// <summary>Gets a value indicating whether the recommendation was sent.</summary>
    [JsonIgnore]
    public bool RecommendationSent { get; private set; }

    /// <summary>Gets a value indicating whether the owner was sent.</summary>
    [JsonIgnore]
    public bool OwnerIdSent { get; private set; }
}
