// <copyright file="GovAuditInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Governance;

/// <summary>The fields of an internal audit; only the fields sent are changed by an update.</summary>
public sealed class GovAuditInput
{
    /// <summary>Gets or sets the plan.</summary>
    public Guid? AuditPlanId
    {
        get;
        set => (field, AuditPlanIdSent) = (value, true);
    }

    /// <summary>Gets or sets the title.</summary>
    public string? Title
    {
        get;
        set => (field, TitleSent) = (value, true);
    }

    /// <summary>Gets or sets the kind of audit.</summary>
    public string? AuditType
    {
        get;
        set => (field, AuditTypeSent) = (value, true);
    }

    /// <summary>Gets or sets the scope.</summary>
    public string? Scope
    {
        get;
        set => (field, ScopeSent) = (value, true);
    }

    /// <summary>Gets or sets the objectives.</summary>
    public string? Objectives
    {
        get;
        set => (field, ObjectivesSent) = (value, true);
    }

    /// <summary>Gets or sets the lead auditor.</summary>
    public Guid? LeadAuditorId
    {
        get;
        set => (field, LeadAuditorIdSent) = (value, true);
    }

    /// <summary>Gets or sets the team.</summary>
    public IReadOnlyList<Guid>? TeamMemberIds
    {
        get;
        set => (field, TeamMemberIdsSent) = (value, true);
    }

    /// <summary>Gets or sets the planned start.</summary>
    public DateOnly? PlannedStart
    {
        get;
        set => (field, PlannedStartSent) = (value, true);
    }

    /// <summary>Gets or sets the planned end.</summary>
    public DateOnly? PlannedEnd
    {
        get;
        set => (field, PlannedEndSent) = (value, true);
    }

    /// <summary>Gets or sets the conclusion.</summary>
    public string? Conclusion
    {
        get;
        set => (field, ConclusionSent) = (value, true);
    }

    /// <summary>Gets a value indicating whether the plan was sent.</summary>
    [JsonIgnore]
    public bool AuditPlanIdSent { get; private set; }

    /// <summary>Gets a value indicating whether the title was sent.</summary>
    [JsonIgnore]
    public bool TitleSent { get; private set; }

    /// <summary>Gets a value indicating whether the kind of audit was sent.</summary>
    [JsonIgnore]
    public bool AuditTypeSent { get; private set; }

    /// <summary>Gets a value indicating whether the scope was sent.</summary>
    [JsonIgnore]
    public bool ScopeSent { get; private set; }

    /// <summary>Gets a value indicating whether the objectives was sent.</summary>
    [JsonIgnore]
    public bool ObjectivesSent { get; private set; }

    /// <summary>Gets a value indicating whether the lead auditor was sent.</summary>
    [JsonIgnore]
    public bool LeadAuditorIdSent { get; private set; }

    /// <summary>Gets a value indicating whether the team was sent.</summary>
    [JsonIgnore]
    public bool TeamMemberIdsSent { get; private set; }

    /// <summary>Gets a value indicating whether the planned start was sent.</summary>
    [JsonIgnore]
    public bool PlannedStartSent { get; private set; }

    /// <summary>Gets a value indicating whether the planned end was sent.</summary>
    [JsonIgnore]
    public bool PlannedEndSent { get; private set; }

    /// <summary>Gets a value indicating whether the conclusion was sent.</summary>
    [JsonIgnore]
    public bool ConclusionSent { get; private set; }
}
