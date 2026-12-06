// <copyright file="BreachDossierFactsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Governance.Breaches;

/// <summary>
/// The facts of a breach notification dossier.
/// </summary>
/// <param name="IncidentCode">The incident code.</param>
/// <param name="Controller">The legal name of the data controller (the tenant).</param>
/// <param name="Title">The title.</param>
/// <param name="Description">The description.</param>
/// <param name="DetectedAt">The detection instant.</param>
/// <param name="NotificationDeadline">The notification deadline.</param>
/// <param name="Severity">The severity.</param>
/// <param name="RiskToRightsAndFreedoms">The risk to the rights and freedoms.</param>
/// <param name="AffectedSubjectsCount">The affected data subjects.</param>
/// <param name="AffectedDataCategories">The categories of the affected data.</param>
/// <param name="ContainmentMeasures">The containment measures.</param>
/// <param name="RemediationPlan">The remediation plan.</param>
/// <param name="LateNotificationReasonRequired">Whether the deadline passed without a notification, which then needs a reason.</param>
public sealed record BreachDossierFactsDto(
    string IncidentCode,
    string Controller,
    string Title,
    string? Description,
    DateTime DetectedAt,
    DateTime NotificationDeadline,
    string Severity,
    string RiskToRightsAndFreedoms,
    int AffectedSubjectsCount,
    IReadOnlyList<string> AffectedDataCategories,
    string? ContainmentMeasures,
    string? RemediationPlan,
    bool LateNotificationReasonRequired);
