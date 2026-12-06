// <copyright file="PrivacyDataBreachDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Compliance.Breaches;

/// <summary>
/// A personal data breach as exposed by the API.
/// </summary>
/// <param name="Id">The breach identifier.</param>
/// <param name="TenantId">The owning tenant.</param>
/// <param name="Title">The title.</param>
/// <param name="Severity">The severity.</param>
/// <param name="DiscoveredAt">When the breach was discovered.</param>
/// <param name="NotificationDeadlineAt">The deadline to notify the authority (72 hours after the discovery).</param>
/// <param name="FdpicNotifiedAt">When the Swiss FDPIC was notified.</param>
/// <param name="GdprAuthorityNotifiedAt">When the EU authority was notified.</param>
/// <param name="SubjectsNotifiedAt">When the data subjects were notified.</param>
/// <param name="AffectedRecordsCount">The affected records.</param>
/// <param name="AffectedSubjectsCount">The affected data subjects.</param>
/// <param name="DataCategories">The categories of the affected data.</param>
/// <param name="Description">The description.</param>
/// <param name="LikelyConsequences">The likely consequences.</param>
/// <param name="MitigationMeasures">The mitigation measures.</param>
/// <param name="RequiresAuthorityNotification">Whether the authority has to be notified.</param>
/// <param name="RequiresSubjectNotification">Whether the data subjects have to be notified.</param>
/// <param name="Status">The status.</param>
/// <param name="ContainedAt">When the breach was contained.</param>
/// <param name="ClosedAt">When the breach was closed.</param>
/// <param name="DelayReason">The reason of a late notification.</param>
/// <param name="AuthorityNotRequiredReason">The reason the authority is not notified.</param>
/// <param name="ReportedBy">The reporting user.</param>
/// <param name="HoursRemaining">The hours left to the deadline, when an authority notification is pending.</param>
/// <param name="IsNotificationOverdue">Whether the authority was not notified in time.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="UpdatedBy">The last updating user.</param>
public sealed record PrivacyDataBreachDto(
    Guid Id,
    Guid? TenantId,
    string Title,
    string Severity,
    DateTime DiscoveredAt,
    DateTime NotificationDeadlineAt,
    DateTime? FdpicNotifiedAt,
    DateTime? GdprAuthorityNotifiedAt,
    DateTime? SubjectsNotifiedAt,
    int AffectedRecordsCount,
    int? AffectedSubjectsCount,
    IReadOnlyList<string> DataCategories,
    string? Description,
    string? LikelyConsequences,
    string? MitigationMeasures,
    bool RequiresAuthorityNotification,
    bool RequiresSubjectNotification,
    string Status,
    DateTime? ContainedAt,
    DateTime? ClosedAt,
    string? DelayReason,
    string? AuthorityNotRequiredReason,
    Guid? ReportedBy,
    double? HoursRemaining,
    bool IsNotificationOverdue,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    Guid? CreatedBy,
    Guid? UpdatedBy);
