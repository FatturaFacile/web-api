// <copyright file="GovObligationInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Governance;

/// <summary>An entry of the compliance calendar, on creation or change.</summary>
public sealed class GovObligationInput
{
    /// <summary>Gets or sets the framework.</summary>
    public string? Framework
    {
        get;
        set => (field, FrameworkSent) = (value, true);
    }

    /// <summary>Gets or sets the jurisdiction.</summary>
    public string? Jurisdiction
    {
        get;
        set => (field, JurisdictionSent) = (value, true);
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

    /// <summary>Gets or sets the legal reference.</summary>
    public string? LegalReference
    {
        get;
        set => (field, LegalReferenceSent) = (value, true);
    }

    /// <summary>Gets or sets how often it recurs.</summary>
    public string? Recurrence
    {
        get;
        set => (field, RecurrenceSent) = (value, true);
    }

    /// <summary>Gets or sets the due date.</summary>
    public DateOnly? DueDate
    {
        get;
        set => (field, DueDateSent) = (value, true);
    }

    /// <summary>Gets or sets the days of notice; null keeps the current or default value.</summary>
    public int? ReminderDays { get; set; }

    /// <summary>Gets or sets the owner.</summary>
    public Guid? OwnerId
    {
        get;
        set => (field, OwnerIdSent) = (value, true);
    }

    /// <summary>Gets or sets the evidence document.</summary>
    public Guid? EvidenceDocumentId
    {
        get;
        set => (field, EvidenceDocumentIdSent) = (value, true);
    }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes
    {
        get;
        set => (field, NotesSent) = (value, true);
    }

    /// <summary>Gets a value indicating whether the framework was sent.</summary>
    [JsonIgnore]
    public bool FrameworkSent { get; private set; }

    /// <summary>Gets a value indicating whether the jurisdiction was sent.</summary>
    [JsonIgnore]
    public bool JurisdictionSent { get; private set; }

    /// <summary>Gets a value indicating whether the title was sent.</summary>
    [JsonIgnore]
    public bool TitleSent { get; private set; }

    /// <summary>Gets a value indicating whether the description was sent.</summary>
    [JsonIgnore]
    public bool DescriptionSent { get; private set; }

    /// <summary>Gets a value indicating whether the legal reference was sent.</summary>
    [JsonIgnore]
    public bool LegalReferenceSent { get; private set; }

    /// <summary>Gets a value indicating whether the recurrence was sent.</summary>
    [JsonIgnore]
    public bool RecurrenceSent { get; private set; }

    /// <summary>Gets a value indicating whether the due date was sent.</summary>
    [JsonIgnore]
    public bool DueDateSent { get; private set; }

    /// <summary>Gets a value indicating whether the owner was sent.</summary>
    [JsonIgnore]
    public bool OwnerIdSent { get; private set; }

    /// <summary>Gets a value indicating whether the evidence document was sent.</summary>
    [JsonIgnore]
    public bool EvidenceDocumentIdSent { get; private set; }

    /// <summary>Gets a value indicating whether the notes were sent.</summary>
    [JsonIgnore]
    public bool NotesSent { get; private set; }
}
