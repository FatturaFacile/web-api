// <copyright file="DataBreachIncidentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Privacy.Governance.Breaches;

/// <summary>
/// A data breach incident.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant.</param>
/// <param name="IncidentCode">The incident code ("BRE-2026-0001").</param>
/// <param name="Title">The title.</param>
/// <param name="Description">The description.</param>
/// <param name="DetectedAt">The detection instant.</param>
/// <param name="NotificationDeadline72h">The instant the authority notification is due.</param>
/// <param name="Jurisdiction">The authorities to notify.</param>
/// <param name="Severity">The severity.</param>
/// <param name="RiskToRightsAndFreedoms">The risk to the rights and freedoms.</param>
/// <param name="AffectedSubjectsCount">The affected data subjects.</param>
/// <param name="AffectedDataCategories">The categories of the affected data.</param>
/// <param name="ContainmentMeasures">The containment measures.</param>
/// <param name="RemediationPlan">The remediation plan.</param>
/// <param name="AuthorityNotifiedAt">The instant the authority was notified.</param>
/// <param name="AuthorityReferenceNumber">The reference the authority assigned.</param>
/// <param name="SubjectsNotifiedAt">The instant the data subjects were notified.</param>
/// <param name="Status">The lifecycle state.</param>
/// <param name="CreatedAt">The creation instant.</param>
/// <param name="UpdatedAt">The last update instant.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="UpdatedBy">The last updating user.</param>
public sealed record DataBreachIncidentDto(
    Guid Id,
    Guid? TenantId,
    string IncidentCode,
    string Title,
    string? Description,
    DateTime DetectedAt,
    [property: JsonPropertyName("notification_deadline_72h")] DateTime NotificationDeadline72h,
    string Jurisdiction,
    string Severity,
    string RiskToRightsAndFreedoms,
    int AffectedSubjectsCount,
    IReadOnlyList<string> AffectedDataCategories,
    string? ContainmentMeasures,
    string? RemediationPlan,
    DateTime? AuthorityNotifiedAt,
    string? AuthorityReferenceNumber,
    DateTime? SubjectsNotifiedAt,
    string Status,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    Guid? CreatedBy,
    Guid? UpdatedBy);
