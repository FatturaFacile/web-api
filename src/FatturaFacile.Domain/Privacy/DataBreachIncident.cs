// <copyright file="DataBreachIncident.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// A personal data breach with its 72 hour notification clock (GDPR art. 33, nLPD art. 24; table
/// "privacy_data_breach_incidents").
/// </summary>
public sealed class DataBreachIncident : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The hours the authority notification is due after the detection.
    /// </summary>
    public const int NotificationWindowHours = 72;

    /// <summary>
    /// The maximum length of the title.
    /// </summary>
    public const int TitleMaxLength = 255;

    /// <summary>
    /// The maximum length of the free texts.
    /// </summary>
    public const int TextMaxLength = 10_000;

    /// <summary>
    /// The maximum length of a data category.
    /// </summary>
    public const int CategoryMaxLength = 120;

    /// <summary>
    /// The maximum length of the authority reference number.
    /// </summary>
    public const int ReferenceMaxLength = 120;

    /// <summary>
    /// The maximum length of the incident code.
    /// </summary>
    public const int CodeMaxLength = 40;

    private readonly List<string> _affectedDataCategories = [];

    /// <summary>
    /// Initializes a new instance of the <see cref="DataBreachIncident"/> class in the "investigating" state.
    /// </summary>
    /// <param name="incidentCode">The incident code ("BRE-2026-0001").</param>
    /// <param name="title">The title.</param>
    /// <param name="detectedAt">The detection instant (UTC); the notification deadline is 72 hours later.</param>
    /// <param name="jurisdiction">The authorities to notify, a <see cref="BreachJurisdictions"/> value.</param>
    /// <param name="severity">The severity, a <see cref="BreachSeverities"/> value.</param>
    /// <param name="riskToRightsAndFreedoms">The risk, a <see cref="BreachRisks"/> value.</param>
    public DataBreachIncident(string incidentCode, string title, DateTime detectedAt, string jurisdiction, string severity, string riskToRightsAndFreedoms)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(incidentCode);
        IncidentCode = incidentCode;
        Title = RequireText(title, nameof(title));
        DetectedAt = detectedAt;
        NotificationDeadline72h = detectedAt.AddHours(NotificationWindowHours);
        Jurisdiction = Require(BreachJurisdictions.IsValid(jurisdiction), jurisdiction, nameof(jurisdiction));
        Severity = Require(BreachSeverities.IsValid(severity), severity, nameof(severity));
        RiskToRightsAndFreedoms = Require(BreachRisks.IsValid(riskToRightsAndFreedoms), riskToRightsAndFreedoms, nameof(riskToRightsAndFreedoms));
        Status = BreachStatuses.Investigating;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the incident code, unique within the tenant.
    /// </summary>
    public string IncidentCode { get; }

    /// <summary>
    /// Gets the title.
    /// </summary>
    public string Title { get; private set; }

    /// <summary>
    /// Gets the description.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Gets the detection instant (UTC).
    /// </summary>
    public DateTime DetectedAt { get; private set; }

    /// <summary>
    /// Gets the instant the authority notification is due.
    /// </summary>
    public DateTime NotificationDeadline72h { get; private set; }

    /// <summary>
    /// Gets the authorities to notify, a <see cref="BreachJurisdictions"/> value.
    /// </summary>
    public string Jurisdiction { get; private set; }

    /// <summary>
    /// Gets the severity, a <see cref="BreachSeverities"/> value.
    /// </summary>
    public string Severity { get; private set; }

    /// <summary>
    /// Gets the risk to the rights and freedoms, a <see cref="BreachRisks"/> value.
    /// </summary>
    public string RiskToRightsAndFreedoms { get; private set; }

    /// <summary>
    /// Gets the number of affected data subjects.
    /// </summary>
    public int AffectedSubjectsCount { get; private set; }

    /// <summary>
    /// Gets the categories of the affected data.
    /// </summary>
    public IReadOnlyList<string> AffectedDataCategories => _affectedDataCategories.AsReadOnly();

    /// <summary>
    /// Gets the containment measures.
    /// </summary>
    public string? ContainmentMeasures { get; private set; }

    /// <summary>
    /// Gets the remediation plan.
    /// </summary>
    public string? RemediationPlan { get; private set; }

    /// <summary>
    /// Gets the instant the authority was notified.
    /// </summary>
    public DateTime? AuthorityNotifiedAt { get; private set; }

    /// <summary>
    /// Gets the reference number the authority assigned.
    /// </summary>
    public string? AuthorityReferenceNumber { get; private set; }

    /// <summary>
    /// Gets the instant the data subjects were notified.
    /// </summary>
    public DateTime? SubjectsNotifiedAt { get; private set; }

    /// <summary>
    /// Gets the lifecycle state, a <see cref="BreachStatuses"/> value.
    /// </summary>
    public string Status { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Changes the title.
    /// </summary>
    /// <param name="title">The title.</param>
    public void Retitle(string title) => Title = RequireText(title, nameof(title));

    /// <summary>
    /// Sets the description.
    /// </summary>
    /// <param name="description">The description, or <see langword="null"/> to clear it.</param>
    public void Describe(string? description) => Description = Clean(description);

    /// <summary>
    /// Moves the detection instant, which moves the notification deadline with it.
    /// </summary>
    /// <param name="detectedAt">The detection instant (UTC).</param>
    public void ChangeDetectedAt(DateTime detectedAt)
    {
        DetectedAt = detectedAt;
        NotificationDeadline72h = detectedAt.AddHours(NotificationWindowHours);
    }

    /// <summary>
    /// Changes the authorities to notify.
    /// </summary>
    /// <param name="jurisdiction">A <see cref="BreachJurisdictions"/> value.</param>
    public void ChangeJurisdiction(string jurisdiction) =>
        Jurisdiction = Require(BreachJurisdictions.IsValid(jurisdiction), jurisdiction, nameof(jurisdiction));

    /// <summary>
    /// Changes the severity.
    /// </summary>
    /// <param name="severity">A <see cref="BreachSeverities"/> value.</param>
    public void ChangeSeverity(string severity) =>
        Severity = Require(BreachSeverities.IsValid(severity), severity, nameof(severity));

    /// <summary>
    /// Changes the risk to the rights and freedoms.
    /// </summary>
    /// <param name="risk">A <see cref="BreachRisks"/> value.</param>
    public void ChangeRisk(string risk) =>
        RiskToRightsAndFreedoms = Require(BreachRisks.IsValid(risk), risk, nameof(risk));

    /// <summary>
    /// Sets the number of affected data subjects.
    /// </summary>
    /// <param name="count">The count, not negative.</param>
    public void SetAffectedSubjectsCount(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        AffectedSubjectsCount = count;
    }

    /// <summary>
    /// Replaces the categories of the affected data.
    /// </summary>
    /// <param name="categories">The categories.</param>
    public void SetAffectedDataCategories(IEnumerable<string> categories)
    {
        ArgumentNullException.ThrowIfNull(categories);
        _affectedDataCategories.Clear();
        _affectedDataCategories.AddRange(categories.Select(c => c.Trim()).Where(c => c.Length > 0));
    }

    /// <summary>
    /// Sets the containment measures.
    /// </summary>
    /// <param name="measures">The measures, or <see langword="null"/> to clear them.</param>
    public void SetContainmentMeasures(string? measures) => ContainmentMeasures = Clean(measures);

    /// <summary>
    /// Sets the remediation plan.
    /// </summary>
    /// <param name="plan">The plan, or <see langword="null"/> to clear it.</param>
    public void SetRemediationPlan(string? plan) => RemediationPlan = Clean(plan);

    /// <summary>
    /// Sets the instant the authority was notified.
    /// </summary>
    /// <param name="at">The instant (UTC), or <see langword="null"/> when the authority is not notified.</param>
    public void SetAuthorityNotifiedAt(DateTime? at) => AuthorityNotifiedAt = at;

    /// <summary>
    /// Sets the reference number the authority assigned.
    /// </summary>
    /// <param name="reference">The reference, or <see langword="null"/> to clear it.</param>
    public void SetAuthorityReferenceNumber(string? reference) => AuthorityReferenceNumber = Clean(reference);

    /// <summary>
    /// Sets the instant the data subjects were notified.
    /// </summary>
    /// <param name="at">The instant (UTC), or <see langword="null"/>.</param>
    public void SetSubjectsNotifiedAt(DateTime? at) => SubjectsNotifiedAt = at;

    /// <summary>
    /// Changes the lifecycle state.
    /// </summary>
    /// <param name="status">A <see cref="BreachStatuses"/> value.</param>
    public void ChangeStatus(string status) =>
        Status = Require(BreachStatuses.IsValid(status), status, nameof(status));

    /// <summary>
    /// Determines whether the authority notification is still pending and the incident is not closed.
    /// </summary>
    /// <returns><see langword="true"/> while the 72 hour countdown is running.</returns>
    public bool IsCountdownActive() =>
        AuthorityNotifiedAt is null && !string.Equals(Status, BreachStatuses.Closed, StringComparison.Ordinal);

    private static string Require(bool valid, string value, string name) =>
        valid ? value : throw new ArgumentException("Unknown value '" + value + "'.", name);

    private static string RequireText(string value, string name) =>
        string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("A value is required.", name) : value.Trim();

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
