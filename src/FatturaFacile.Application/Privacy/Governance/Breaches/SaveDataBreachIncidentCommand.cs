// <copyright file="SaveDataBreachIncidentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Governance.Breaches;

/// <summary>
/// Creates or updates a data breach incident ("POST /api/v1/privacy/breaches", "PUT /api/v1/privacy/breaches/{id}"). On
/// creation the title, jurisdiction, severity and risk are required; on update every field is optional (Laravel
/// "sometimes").
/// </summary>
public sealed record SaveDataBreachIncidentCommand : ICommand<DataBreachIncidentDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the incident to update, or <see langword="null"/> to create one.
    /// </summary>
    public Guid? Id { get; init; }

    /// <summary>
    /// Gets the title.
    /// </summary>
    public Optional<string?> Title { get; init; }

    /// <summary>
    /// Gets the description.
    /// </summary>
    public Optional<string?> Description { get; init; }

    /// <summary>
    /// Gets the detection instant (UTC); on creation it defaults to now.
    /// </summary>
    public Optional<DateTime?> DetectedAt { get; init; }

    /// <summary>
    /// Gets the authorities to notify.
    /// </summary>
    public Optional<string?> Jurisdiction { get; init; }

    /// <summary>
    /// Gets the severity.
    /// </summary>
    public Optional<string?> Severity { get; init; }

    /// <summary>
    /// Gets the risk to the rights and freedoms.
    /// </summary>
    public Optional<string?> RiskToRightsAndFreedoms { get; init; }

    /// <summary>
    /// Gets the number of affected data subjects.
    /// </summary>
    public Optional<int?> AffectedSubjectsCount { get; init; }

    /// <summary>
    /// Gets the categories of the affected data.
    /// </summary>
    public Optional<IReadOnlyList<string>?> AffectedDataCategories { get; init; }

    /// <summary>
    /// Gets the containment measures.
    /// </summary>
    public Optional<string?> ContainmentMeasures { get; init; }

    /// <summary>
    /// Gets the remediation plan.
    /// </summary>
    public Optional<string?> RemediationPlan { get; init; }

    /// <summary>
    /// Gets the instant the authority was notified.
    /// </summary>
    public Optional<DateTime?> AuthorityNotifiedAt { get; init; }

    /// <summary>
    /// Gets the reference the authority assigned.
    /// </summary>
    public Optional<string?> AuthorityReferenceNumber { get; init; }

    /// <summary>
    /// Gets the instant the data subjects were notified.
    /// </summary>
    public Optional<DateTime?> SubjectsNotifiedAt { get; init; }

    /// <summary>
    /// Gets the lifecycle state.
    /// </summary>
    public Optional<string?> Status { get; init; }
}
