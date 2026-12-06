// <copyright file="PrivacyDataBreach.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// An entry of the register of personal data breaches (table "privacy_data_breaches", GDPR art. 33, nLPD art. 24). The
/// 72 hour notification deadline runs from the discovery of the breach.
/// </summary>
/// <param name="title">The title.</param>
/// <param name="severity">The severity, one of <see cref="PrivacyBreachSeverities.All"/>.</param>
/// <param name="discoveredAt">When the company became aware of the breach (UTC).</param>
public sealed class PrivacyDataBreach(string title, string severity, DateTime discoveredAt) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The hours between the discovery and the notification deadline.
    /// </summary>
    public const int NotificationDeadlineHours = 72;

    /// <summary>
    /// The maximum length of the title.
    /// </summary>
    public const int TitleMaxLength = 190;

    /// <summary>
    /// The maximum length of the description.
    /// </summary>
    public const int DescriptionMaxLength = 4000;

    /// <summary>
    /// The maximum length of the consequences, measures and reasons.
    /// </summary>
    public const int NoteMaxLength = 2000;

    /// <summary>
    /// The maximum length of a data category.
    /// </summary>
    public const int CategoryMaxLength = 80;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the title.
    /// </summary>
    public string Title { get; } = CatalogText.Required(title, TitleMaxLength, nameof(title));

    /// <summary>
    /// Gets the severity.
    /// </summary>
    public string Severity { get; } = severity;

    /// <summary>
    /// Gets when the company became aware of the breach.
    /// </summary>
    public DateTime DiscoveredAt { get; } = discoveredAt;

    /// <summary>
    /// Gets the deadline to notify the authority.
    /// </summary>
    public DateTime NotificationDeadlineAt { get; } = discoveredAt.AddHours(NotificationDeadlineHours);

    /// <summary>
    /// Gets when the Swiss FDPIC was notified.
    /// </summary>
    public DateTime? FdpicNotifiedAt { get; private set; }

    /// <summary>
    /// Gets when the EU authority was notified.
    /// </summary>
    public DateTime? GdprAuthorityNotifiedAt { get; private set; }

    /// <summary>
    /// Gets when the data subjects were notified.
    /// </summary>
    public DateTime? SubjectsNotifiedAt { get; private set; }

    /// <summary>
    /// Gets the number of affected records.
    /// </summary>
    public int AffectedRecordsCount { get; private set; }

    /// <summary>
    /// Gets the number of affected data subjects.
    /// </summary>
    public int? AffectedSubjectsCount { get; private set; }

    /// <summary>
    /// Gets the categories of the affected data.
    /// </summary>
    public IReadOnlyList<string> DataCategories { get; private set; } = [];

    /// <summary>
    /// Gets the description.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Gets the likely consequences.
    /// </summary>
    public string? LikelyConsequences { get; private set; }

    /// <summary>
    /// Gets the mitigation measures.
    /// </summary>
    public string? MitigationMeasures { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the authority has to be notified.
    /// </summary>
    public bool RequiresAuthorityNotification { get; private set; } = PrivacyBreachSeverities.RequiresAuthorityNotification(severity);

    /// <summary>
    /// Gets a value indicating whether the data subjects have to be notified.
    /// </summary>
    public bool RequiresSubjectNotification { get; } = PrivacyBreachSeverities.RequiresSubjectNotification(severity);

    /// <summary>
    /// Gets the status, one of <see cref="PrivacyBreachStatuses"/>.
    /// </summary>
    public string Status { get; private set; } = PrivacyBreachStatuses.Investigating;

    /// <summary>
    /// Gets when the breach was contained.
    /// </summary>
    public DateTime? ContainedAt { get; private set; }

    /// <summary>
    /// Gets when the breach was closed.
    /// </summary>
    public DateTime? ClosedAt { get; private set; }

    /// <summary>
    /// Gets the reason of a late notification.
    /// </summary>
    public string? DelayReason { get; private set; }

    /// <summary>
    /// Gets the reason why the authority does not need to be notified.
    /// </summary>
    public string? AuthorityNotRequiredReason { get; private set; }

    /// <summary>
    /// Gets the user that reported the breach.
    /// </summary>
    public Guid? ReportedBy { get; private set; }

    /// <summary>
    /// Gets when the authority was notified, whichever authority it was.
    /// </summary>
    public DateTime? AuthorityNotifiedAt => GdprAuthorityNotifiedAt ?? FdpicNotifiedAt;

    /// <summary>
    /// Gets a value indicating whether the authority notification is required and still missing.
    /// </summary>
    public bool AwaitsAuthorityNotification => RequiresAuthorityNotification && AuthorityNotifiedAt is null;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the details reported with the breach.
    /// </summary>
    /// <param name="description">The description.</param>
    /// <param name="affectedRecordsCount">The affected records.</param>
    /// <param name="affectedSubjectsCount">The affected data subjects.</param>
    /// <param name="dataCategories">The categories of the affected data.</param>
    /// <param name="likelyConsequences">The likely consequences.</param>
    /// <param name="mitigationMeasures">The mitigation measures.</param>
    /// <param name="reportedBy">The reporting user.</param>
    public void Report(string? description, int affectedRecordsCount, int? affectedSubjectsCount, IEnumerable<string> dataCategories, string? likelyConsequences, string? mitigationMeasures, Guid? reportedBy)
    {
        ArgumentNullException.ThrowIfNull(dataCategories);
        Description = CatalogText.Optional(description, DescriptionMaxLength, nameof(description));
        AffectedRecordsCount = affectedRecordsCount;
        AffectedSubjectsCount = affectedSubjectsCount;
        DataCategories = [.. dataCategories];
        LikelyConsequences = CatalogText.Optional(likelyConsequences, NoteMaxLength, nameof(likelyConsequences));
        MitigationMeasures = CatalogText.Optional(mitigationMeasures, NoteMaxLength, nameof(mitigationMeasures));
        ReportedBy = reportedBy;
    }

    /// <summary>
    /// Gets the hours left to the deadline (negative when it passed), or <see langword="null"/> when no authority notification is pending.
    /// </summary>
    /// <param name="now">The current time (UTC).</param>
    /// <returns>The hours, rounded to one decimal.</returns>
    public double? HoursRemaining(DateTime now) =>
        AwaitsAuthorityNotification ? Math.Round((NotificationDeadlineAt - now).TotalMinutes / 60d, 1, MidpointRounding.AwayFromZero) : null;

    /// <summary>
    /// Determines whether the authority was not notified within the deadline: still pending after it, or notified late.
    /// </summary>
    /// <param name="now">The current time (UTC).</param>
    /// <returns><see langword="true"/> when the notification is overdue.</returns>
    public bool IsNotificationOverdue(DateTime now) =>
        RequiresAuthorityNotification && (AuthorityNotifiedAt is { } notified ? notified > NotificationDeadlineAt : NotificationDeadlineAt < now);

    /// <summary>
    /// Marks the breach as contained.
    /// </summary>
    /// <param name="measures">The measures taken, kept as they are when <see langword="null"/>.</param>
    /// <param name="now">The current time (UTC).</param>
    /// <exception cref="PrivacyWorkflowException">The breach is not being investigated.</exception>
    public void Contain(string? measures, DateTime now)
    {
        Require(PrivacyBreachStatuses.Investigating);
        Status = PrivacyBreachStatuses.Contained;
        ContainedAt = now;
        MitigationMeasures = CatalogText.Optional(measures, NoteMaxLength, nameof(measures)) ?? MitigationMeasures;
    }

    /// <summary>
    /// Records the notification of the supervisory authority.
    /// </summary>
    /// <param name="regulation">"nLPD" (FDPIC) or "GDPR".</param>
    /// <param name="notifiedAt">When it happened (UTC).</param>
    /// <param name="delayReason">The reason of a late notification.</param>
    /// <exception cref="PrivacyWorkflowException">The step is not allowed.</exception>
    public void NotifyAuthority(string regulation, DateTime notifiedAt, string? delayReason)
    {
        Require(PrivacyBreachStatuses.Investigating, PrivacyBreachStatuses.Contained, PrivacyBreachStatuses.Notified);
        if (AuthorityNotifiedAt is not null)
        {
            throw new PrivacyWorkflowException("The authority was already notified for this breach.");
        }

        if (notifiedAt < DiscoveredAt)
        {
            throw new PrivacyWorkflowException("The notification cannot precede the discovery of the breach.");
        }

        if (notifiedAt > NotificationDeadlineAt && string.IsNullOrWhiteSpace(delayReason))
        {
            throw new PrivacyWorkflowException("The 72 hour deadline passed: the reason for the delay is required (art. 33(1) GDPR).");
        }

        if (string.Equals(regulation, PrivacyRegulations.Gdpr, StringComparison.Ordinal))
        {
            GdprAuthorityNotifiedAt = notifiedAt;
        }
        else
        {
            FdpicNotifiedAt = notifiedAt;
        }

        DelayReason = CatalogText.Optional(delayReason, NoteMaxLength, nameof(delayReason)) ?? DelayReason;
        RequiresAuthorityNotification = true;
        Status = PrivacyBreachStatuses.Notified;
    }

    /// <summary>
    /// Declares that the authority does not need to be notified, with the reason.
    /// </summary>
    /// <param name="reason">The accountability record.</param>
    /// <exception cref="PrivacyWorkflowException">The breach is already notified or closed.</exception>
    public void MarkNotificationNotRequired(string reason)
    {
        Require(PrivacyBreachStatuses.Investigating, PrivacyBreachStatuses.Contained);
        RequiresAuthorityNotification = false;
        AuthorityNotRequiredReason = CatalogText.Required(reason, NoteMaxLength, nameof(reason));
    }

    /// <summary>
    /// Records the notification of the data subjects.
    /// </summary>
    /// <param name="notifiedAt">When it happened (UTC).</param>
    /// <exception cref="PrivacyWorkflowException">The breach is closed.</exception>
    public void NotifySubjects(DateTime notifiedAt)
    {
        Require(PrivacyBreachStatuses.Investigating, PrivacyBreachStatuses.Contained, PrivacyBreachStatuses.Notified);
        SubjectsNotifiedAt = notifiedAt;
    }

    /// <summary>
    /// Closes the breach once the required notifications are done.
    /// </summary>
    /// <param name="now">The current time (UTC).</param>
    /// <exception cref="PrivacyWorkflowException">A required notification is missing or the breach is closed.</exception>
    public void Close(DateTime now)
    {
        Require(PrivacyBreachStatuses.Investigating, PrivacyBreachStatuses.Contained, PrivacyBreachStatuses.Notified);
        if (AwaitsAuthorityNotification)
        {
            throw new PrivacyWorkflowException("Notify the authority, or declare the notification not required with a reason, before closing the breach.");
        }

        if (RequiresSubjectNotification && SubjectsNotifiedAt is null)
        {
            throw new PrivacyWorkflowException("The data subjects must be notified before closing the breach.");
        }

        Status = PrivacyBreachStatuses.Closed;
        ClosedAt = now;
    }

    private void Require(params string[] allowed)
    {
        if (!allowed.Contains(Status, StringComparer.Ordinal))
        {
            throw new PrivacyWorkflowException($"Breach is {Status}: expected {string.Join(" or ", allowed)}.");
        }
    }
}
