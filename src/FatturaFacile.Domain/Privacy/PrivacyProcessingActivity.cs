// <copyright file="PrivacyProcessingActivity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// An entry of the record of processing activities (table "privacy_processing_activities", GDPR art. 30, nLPD art. 12).
/// </summary>
/// <param name="title">The title.</param>
/// <param name="purpose">The purpose.</param>
/// <param name="legalBasis">The legal basis.</param>
/// <param name="retentionPeriod">The retention period, as text.</param>
public sealed class PrivacyProcessingActivity(string title, string purpose, string legalBasis, string retentionPeriod) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The status of an activity in use.
    /// </summary>
    public const string StatusActive = "active";

    /// <summary>
    /// The status of an archived activity.
    /// </summary>
    public const string StatusArchived = "archived";

    /// <summary>
    /// The maximum length of the title.
    /// </summary>
    public const int TitleMaxLength = 190;

    /// <summary>
    /// The maximum length of the purpose and of the security measures.
    /// </summary>
    public const int TextMaxLength = 2000;

    /// <summary>
    /// The maximum length of the legal basis.
    /// </summary>
    public const int LegalBasisMaxLength = 60;

    /// <summary>
    /// The maximum length of the retention period.
    /// </summary>
    public const int RetentionMaxLength = 120;

    /// <summary>
    /// The maximum length of the transfer safeguards and of a category.
    /// </summary>
    public const int ShortMaxLength = 80;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the title.
    /// </summary>
    public string Title { get; } = CatalogText.Required(title, TitleMaxLength, nameof(title));

    /// <summary>
    /// Gets the purpose.
    /// </summary>
    public string Purpose { get; } = CatalogText.Required(purpose, TextMaxLength, nameof(purpose));

    /// <summary>
    /// Gets the legal basis.
    /// </summary>
    public string LegalBasis { get; } = CatalogText.Required(legalBasis, LegalBasisMaxLength, nameof(legalBasis));

    /// <summary>
    /// Gets the categories of processed data.
    /// </summary>
    public IReadOnlyList<string> DataCategories { get; private set; } = [];

    /// <summary>
    /// Gets the categories of data subjects.
    /// </summary>
    public IReadOnlyList<string> SubjectCategories { get; private set; } = [];

    /// <summary>
    /// Gets the recipients.
    /// </summary>
    public IReadOnlyList<string>? Recipients { get; private set; }

    /// <summary>
    /// Gets the countries the data are transferred to.
    /// </summary>
    public IReadOnlyList<string>? CrossBorderCountries { get; private set; }

    /// <summary>
    /// Gets the safeguards of the transfers.
    /// </summary>
    public string? TransferSafeguards { get; private set; }

    /// <summary>
    /// Gets the retention period.
    /// </summary>
    public string RetentionPeriod { get; } = CatalogText.Required(retentionPeriod, RetentionMaxLength, nameof(retentionPeriod));

    /// <summary>
    /// Gets the security measures.
    /// </summary>
    public string? SecurityMeasures { get; private set; }

    /// <summary>
    /// Gets the status.
    /// </summary>
    public string Status { get; private set; } = StatusActive;

    /// <summary>
    /// Gets the version of the entry.
    /// </summary>
    public int Version { get; } = 1;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the categories, recipients, transfers, measures and status.
    /// </summary>
    /// <param name="dataCategories">The data categories.</param>
    /// <param name="subjectCategories">The subject categories.</param>
    /// <param name="recipients">The recipients.</param>
    /// <param name="crossBorderCountries">The transfer countries.</param>
    /// <param name="transferSafeguards">The transfer safeguards.</param>
    /// <param name="securityMeasures">The security measures.</param>
    /// <param name="status">The status, active when <see langword="null"/>.</param>
    public void Describe(IEnumerable<string> dataCategories, IEnumerable<string> subjectCategories, IEnumerable<string>? recipients, IEnumerable<string>? crossBorderCountries, string? transferSafeguards, string? securityMeasures, string? status)
    {
        ArgumentNullException.ThrowIfNull(dataCategories);
        ArgumentNullException.ThrowIfNull(subjectCategories);
        DataCategories = [.. dataCategories];
        SubjectCategories = [.. subjectCategories];
        Recipients = recipients is null ? null : [.. recipients];
        CrossBorderCountries = crossBorderCountries is null ? null : [.. crossBorderCountries];
        TransferSafeguards = CatalogText.Optional(transferSafeguards, ShortMaxLength, nameof(transferSafeguards));
        SecurityMeasures = CatalogText.Optional(securityMeasures, TextMaxLength, nameof(securityMeasures));
        Status = status ?? StatusActive;
    }
}
