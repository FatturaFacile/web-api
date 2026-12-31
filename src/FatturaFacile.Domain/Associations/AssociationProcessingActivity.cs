// <copyright file="AssociationProcessingActivity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// A version of a processing activity of the data protection register ("assoc_processing_activities"). A draft is edited;
/// once final it is frozen, and a change means a new version of the same family, which supersedes the previous one when
/// finalized.
/// </summary>
public sealed class AssociationProcessingActivity : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The status of a version that can still be edited.</summary>
    public const string DraftStatus = "draft";

    /// <summary>The status of the version in force.</summary>
    public const string FinalStatus = "final";

    /// <summary>The status of a version replaced by a later one.</summary>
    public const string SupersededStatus = "superseded";

    /// <summary>The lawful bases of Article 6(1) of Regulation (EU) 2016/679, points (a) to (f).</summary>
    public static readonly IReadOnlyList<string> AllowedLegalBases = ["consent", "contract", "legal_obligation", "vital_interests", "public_task", "legitimate_interests"];

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the identifier shared by the versions of one activity.</summary>
    public Guid FamilyId { get; set; }

    /// <summary>Gets or sets the version number, from 1.</summary>
    public int Version { get; set; } = 1;

    /// <summary>Gets or sets the status ("draft", "final", "superseded").</summary>
    public string Status { get; set; } = DraftStatus;

    /// <summary>Gets or sets the version this one was copied from.</summary>
    public Guid? PreviousVersionId { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the categories of data subjects.</summary>
    public IReadOnlyList<string>? DataSubjects { get; set; } = [];

    /// <summary>Gets or sets the categories of personal data.</summary>
    public IReadOnlyList<string>? DataCategories { get; set; } = [];

    /// <summary>Gets or sets a value indicating whether special categories of data are processed.</summary>
    public bool SpecialCategories { get; set; }

    /// <summary>Gets or sets the purposes.</summary>
    public IReadOnlyList<string>? Purposes { get; set; } = [];

    /// <summary>Gets or sets the legal bases.</summary>
    public IReadOnlyList<string>? LegalBases { get; set; } = [];

    /// <summary>Gets or sets how the data are collected.</summary>
    public IReadOnlyList<string>? CollectionMethods { get; set; }

    /// <summary>Gets or sets where the data are stored.</summary>
    public string? Storage { get; set; }

    /// <summary>Gets or sets the retention period.</summary>
    public string Retention { get; set; } = string.Empty;

    /// <summary>Gets or sets the recipients.</summary>
    public IReadOnlyList<string>? Recipients { get; set; }

    /// <summary>Gets or sets the transfers outside the European Union.</summary>
    public string? TransfersOutsideEu { get; set; }

    /// <summary>Gets or sets the security measures.</summary>
    public string? SecurityMeasures { get; set; }

    /// <summary>Gets or sets what happens to the data at the end of the processing.</summary>
    public string? EndOfProcessing { get; set; }

    /// <summary>Gets or sets when the version became final.</summary>
    public DateTime? FinalizedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
