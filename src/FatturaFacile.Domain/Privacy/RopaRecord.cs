// <copyright file="RopaRecord.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// A record of processing activities entry (RoPA, GDPR art. 30, nLPD art. 12; table "privacy_ropa_records").
/// </summary>
/// <param name="activityCode">The activity code, unique within the tenant.</param>
/// <param name="activityName">The activity name.</param>
/// <param name="purpose">The purpose of the processing.</param>
/// <param name="legalBasis">The legal basis, a <see cref="RopaLegalBases"/> value.</param>
/// <param name="retentionPeriodMonths">The retention period, in months.</param>
public sealed class RopaRecord(string activityCode, string activityName, string purpose, string legalBasis, int retentionPeriodMonths) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the activity code.
    /// </summary>
    public const int CodeMaxLength = 40;

    /// <summary>
    /// The maximum length of the activity name.
    /// </summary>
    public const int NameMaxLength = 255;

    /// <summary>
    /// The maximum length of the purpose.
    /// </summary>
    public const int PurposeMaxLength = 5000;

    /// <summary>
    /// The maximum length of a category entry.
    /// </summary>
    public const int CategoryMaxLength = 120;

    /// <summary>
    /// The maximum length of a technical or organizational measure.
    /// </summary>
    public const int MeasureMaxLength = 255;

    /// <summary>
    /// The maximum length of a transfer country code.
    /// </summary>
    public const int CountryCodeMaxLength = 8;

    /// <summary>
    /// The maximum length of a transfer safeguard mechanism.
    /// </summary>
    public const int SafeguardMaxLength = 255;

    /// <summary>
    /// The maximum retention period, in months.
    /// </summary>
    public const int MaxRetentionMonths = 1200;

    /// <summary>
    /// The maximum length of the retention legal reference.
    /// </summary>
    public const int ReferenceMaxLength = 500;

    private readonly List<string> _dataSubjectCategories = [];
    private readonly List<string> _personalDataCategories = [];
    private readonly List<string> _recipientCategories = [];
    private readonly List<RopaCrossBorderTransfer> _crossBorderTransfers = [];
    private readonly List<string> _technicalOrganizationalMeasures = [];

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the activity code.
    /// </summary>
    public string ActivityCode { get; private set; } = RequireText(activityCode, nameof(activityCode));

    /// <summary>
    /// Gets the activity name.
    /// </summary>
    public string ActivityName { get; private set; } = RequireText(activityName, nameof(activityName));

    /// <summary>
    /// Gets the purpose of the processing.
    /// </summary>
    public string Purpose { get; private set; } = RequireText(purpose, nameof(purpose));

    /// <summary>
    /// Gets the legal basis, a <see cref="RopaLegalBases"/> value.
    /// </summary>
    public string LegalBasis { get; private set; } = RequireBasis(legalBasis);

    /// <summary>
    /// Gets the categories of data subjects.
    /// </summary>
    public IReadOnlyList<string> DataSubjectCategories => _dataSubjectCategories.AsReadOnly();

    /// <summary>
    /// Gets the categories of personal data.
    /// </summary>
    public IReadOnlyList<string> PersonalDataCategories => _personalDataCategories.AsReadOnly();

    /// <summary>
    /// Gets the categories of recipients.
    /// </summary>
    public IReadOnlyList<string> RecipientCategories => _recipientCategories.AsReadOnly();

    /// <summary>
    /// Gets the transfers to other countries.
    /// </summary>
    public IReadOnlyList<RopaCrossBorderTransfer> CrossBorderTransfers => _crossBorderTransfers.AsReadOnly();

    /// <summary>
    /// Gets a value indicating whether the activity transfers data to other countries (kept for filtering).
    /// </summary>
    public bool HasCrossBorderTransfers { get; private set; }

    /// <summary>
    /// Gets the technical and organizational measures.
    /// </summary>
    public IReadOnlyList<string> TechnicalOrganizationalMeasures => _technicalOrganizationalMeasures.AsReadOnly();

    /// <summary>
    /// Gets the retention period, in months.
    /// </summary>
    public int RetentionPeriodMonths { get; private set; } = RequireMonths(retentionPeriodMonths);

    /// <summary>
    /// Gets the legal reference of the retention period.
    /// </summary>
    public string? RetentionLegalReference { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the activity is active.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Changes the activity code.
    /// </summary>
    /// <param name="code">The code.</param>
    public void ChangeCode(string code) => ActivityCode = RequireText(code, nameof(code));

    /// <summary>
    /// Changes the activity name.
    /// </summary>
    /// <param name="name">The name.</param>
    public void Rename(string name) => ActivityName = RequireText(name, nameof(name));

    /// <summary>
    /// Changes the purpose.
    /// </summary>
    /// <param name="purpose">The purpose.</param>
    public void ChangePurpose(string purpose) => Purpose = RequireText(purpose, nameof(purpose));

    /// <summary>
    /// Changes the legal basis.
    /// </summary>
    /// <param name="legalBasis">A <see cref="RopaLegalBases"/> value.</param>
    public void ChangeLegalBasis(string legalBasis) => LegalBasis = RequireBasis(legalBasis);

    /// <summary>
    /// Replaces the categories of data subjects.
    /// </summary>
    /// <param name="categories">The categories.</param>
    public void SetDataSubjectCategories(IEnumerable<string> categories) => Replace(_dataSubjectCategories, categories);

    /// <summary>
    /// Replaces the categories of personal data.
    /// </summary>
    /// <param name="categories">The categories.</param>
    public void SetPersonalDataCategories(IEnumerable<string> categories) => Replace(_personalDataCategories, categories);

    /// <summary>
    /// Replaces the categories of recipients.
    /// </summary>
    /// <param name="categories">The categories.</param>
    public void SetRecipientCategories(IEnumerable<string> categories) => Replace(_recipientCategories, categories);

    /// <summary>
    /// Replaces the technical and organizational measures.
    /// </summary>
    /// <param name="measures">The measures.</param>
    public void SetTechnicalOrganizationalMeasures(IEnumerable<string> measures) => Replace(_technicalOrganizationalMeasures, measures);

    /// <summary>
    /// Replaces the transfers to other countries.
    /// </summary>
    /// <param name="transfers">The transfers.</param>
    public void SetCrossBorderTransfers(IEnumerable<RopaCrossBorderTransfer> transfers)
    {
        ArgumentNullException.ThrowIfNull(transfers);
        _crossBorderTransfers.Clear();
        _crossBorderTransfers.AddRange(transfers);
        HasCrossBorderTransfers = _crossBorderTransfers.Count > 0;
    }

    /// <summary>
    /// Changes the retention period.
    /// </summary>
    /// <param name="months">The months, between 0 and <see cref="MaxRetentionMonths"/>.</param>
    public void ChangeRetentionPeriod(int months) => RetentionPeriodMonths = RequireMonths(months);

    /// <summary>
    /// Sets the legal reference of the retention period.
    /// </summary>
    /// <param name="reference">The reference, or <see langword="null"/> to clear it.</param>
    public void SetRetentionLegalReference(string? reference) =>
        RetentionLegalReference = string.IsNullOrWhiteSpace(reference) ? null : reference.Trim();

    /// <summary>
    /// Activates or deactivates the activity.
    /// </summary>
    /// <param name="active">The new state.</param>
    public void SetActive(bool active) => IsActive = active;

    private static string RequireText(string value, string name) =>
        string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("A value is required.", name) : value.Trim();

    private static string RequireBasis(string basis) =>
        RopaLegalBases.IsValid(basis) ? basis : throw new ArgumentException("Unknown legal basis '" + basis + "'.", nameof(basis));

    private static int RequireMonths(int months)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(months);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(months, MaxRetentionMonths);
        return months;
    }

    private static void Replace(List<string> target, IEnumerable<string> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        target.Clear();
        target.AddRange(values.Select(v => v.Trim()).Where(v => v.Length > 0));
    }
}
