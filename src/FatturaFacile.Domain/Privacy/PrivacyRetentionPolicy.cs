// <copyright file="PrivacyRetentionPolicy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// The automatic retention policy of a table (table "privacy_retention_policies"): rows older than the configured number
/// of days are anonymised, never deleted.
/// </summary>
/// <param name="entryKey">The key of the registered table.</param>
public sealed class PrivacyRetentionPolicy(string entryKey) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The only action of a policy.
    /// </summary>
    public const string ActionAnonymise = "anonymise";

    /// <summary>
    /// The longest retention, in days.
    /// </summary>
    public const int MaxRetentionDays = 36500;

    /// <summary>
    /// The maximum length of the entry key.
    /// </summary>
    public const int EntryKeyMaxLength = 120;

    /// <summary>
    /// The maximum length of the legal basis note.
    /// </summary>
    public const int NoteMaxLength = 2000;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the key of the registered table.
    /// </summary>
    public string EntryKey { get; } = CatalogText.Required(entryKey, EntryKeyMaxLength, nameof(entryKey));

    /// <summary>
    /// Gets the days after which a row is anonymised.
    /// </summary>
    public int RetentionDays { get; private set; } = 1;

    /// <summary>
    /// Gets the action on expiry.
    /// </summary>
    public string Action { get; private set; } = ActionAnonymise;

    /// <summary>
    /// Gets a value indicating whether the policy runs.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>
    /// Gets the legal basis note.
    /// </summary>
    public string? LegalBasisNote { get; private set; }

    /// <summary>
    /// Gets when the policy last anonymised rows.
    /// </summary>
    public DateTime? LastRunAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the period, the state and the note.
    /// </summary>
    /// <param name="retentionDays">The days, at least 1.</param>
    /// <param name="isActive">Whether the policy runs.</param>
    /// <param name="legalBasisNote">The legal basis note.</param>
    /// <exception cref="PrivacyWorkflowException">The days are out of range.</exception>
    public void Configure(int retentionDays, bool isActive, string? legalBasisNote)
    {
        if (retentionDays is < 1 or > MaxRetentionDays)
        {
            throw new PrivacyWorkflowException("The retention period must be at least 1 day.");
        }

        RetentionDays = retentionDays;
        IsActive = isActive;
        Action = ActionAnonymise;
        LegalBasisNote = CatalogText.Optional(legalBasisNote, NoteMaxLength, nameof(legalBasisNote));
    }

    /// <summary>
    /// Records that the policy anonymised rows.
    /// </summary>
    /// <param name="at">When (UTC).</param>
    public void MarkRun(DateTime at) => LastRunAt = at;
}
