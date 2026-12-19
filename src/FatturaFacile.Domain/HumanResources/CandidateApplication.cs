// <copyright file="CandidateApplication.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The application of a candidate to a job opening, shown as a card on the recruiting board; the personal data are stored protected.</summary>
public sealed class CandidateApplication : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the reference shown to the candidate (APP-date-code).</summary>
    public string Reference { get; set; } = string.Empty;

    /// <summary>Gets or sets the opening applied for.</summary>
    public Guid JobOpeningId { get; set; }

    /// <summary>Gets or sets the first name, protected before it is stored.</summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>Gets or sets the last name, protected before it is stored.</summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>Gets or sets the e-mail address, protected before it is stored.</summary>
    public string? Email { get; set; }

    /// <summary>Gets or sets the phone number, protected before it is stored.</summary>
    public string? Phone { get; set; }

    /// <summary>Gets or sets the cover letter, protected before it is stored.</summary>
    public string? CoverLetter { get; set; }

    /// <summary>Gets or sets the language of the candidate.</summary>
    public string Locale { get; set; } = RecruitingLocales.English;

    /// <summary>Gets or sets where the application came from (see <see cref="ApplicationSources"/>).</summary>
    public string Source { get; set; } = ApplicationSources.CareersPage;

    /// <summary>Gets or sets the stage of the pipeline (see <see cref="ApplicationStages"/>).</summary>
    public string Stage { get; set; } = ApplicationStages.Applied;

    /// <summary>Gets or sets the instant the application entered the stage.</summary>
    public DateTime? StageEnteredAt { get; set; }

    /// <summary>Gets or sets the position of the card in its column.</summary>
    public int BoardPosition { get; set; }

    /// <summary>Gets or sets the storage key of the CV.</summary>
    public string? CvStorageKey { get; set; }

    /// <summary>Gets or sets the original file name of the CV.</summary>
    public string? CvOriginalName { get; set; }

    /// <summary>Gets or sets the media type of the CV.</summary>
    public string? CvMimeType { get; set; }

    /// <summary>Gets or sets the size of the CV in bytes.</summary>
    public long? CvSizeBytes { get; set; }

    /// <summary>Gets or sets the parse status of the CV (see <see cref="CvParseStatuses"/>).</summary>
    public string CvParseStatus { get; set; } = CvParseStatuses.NotProvided;

    /// <summary>Gets or sets the skills read from the CV, as a JSON array.</summary>
    public string Skills { get; set; } = "[]";

    /// <summary>Gets or sets the instant the candidate consented to the processing of the data.</summary>
    public DateTime? ConsentGivenAt { get; set; }

    /// <summary>Gets or sets the version of the consent text the candidate accepted.</summary>
    public string? ConsentTextVersion { get; set; }

    /// <summary>Gets or sets the instant the consent ends.</summary>
    public DateTime? PrivacyConsentExpiresAt { get; set; }

    /// <summary>Gets or sets the months the application is kept.</summary>
    public int RetentionMonths { get; set; }

    /// <summary>Gets or sets the instant the personal data were erased.</summary>
    public DateTime? AnonymizedAt { get; set; }

    /// <summary>Gets or sets the internal notes of the recruiters, protected before they are stored.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets why the candidate was rejected.</summary>
    public string? RejectionReasonCode { get; set; }

    /// <summary>Gets or sets the note of the rejection, protected before it is stored.</summary>
    public string? RejectionNote { get; set; }

    /// <summary>Gets or sets when the privacy consent was extended last.</summary>
    public DateTime? ConsentExtendedAt { get; set; }

    /// <summary>Gets or sets the employee the candidate became.</summary>
    public Guid? HiredEmployeeId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
