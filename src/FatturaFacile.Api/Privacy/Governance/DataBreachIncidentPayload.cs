// <copyright file="DataBreachIncidentPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Privacy.Governance.Breaches;
using FluentValidation;

namespace FatturaFacile.Api.Privacy.Governance;

/// <summary>
/// The fields of a data breach incident request body.
/// </summary>
public sealed class DataBreachIncidentPayload
{
    private readonly JsonFieldReader _reader;

    private DataBreachIncidentPayload(JsonFieldReader reader, SaveDataBreachIncidentCommand command)
    {
        _reader = reader;
        Command = command;
    }

    /// <summary>
    /// Gets the command built from the body.
    /// </summary>
    public SaveDataBreachIncidentCommand Command { get; }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="id">The incident to update, or <see langword="null"/> to create one.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static DataBreachIncidentPayload Parse(JsonElement body, Guid? id = null)
    {
        var reader = new JsonFieldReader();
        var command = new SaveDataBreachIncidentCommand
        {
            Id = id,
            Title = reader.ReadString(body, "title"),
            Description = reader.ReadString(body, "description"),
            DetectedAt = reader.ReadDate(body, "detected_at"),
            Jurisdiction = reader.ReadString(body, "jurisdiction"),
            Severity = reader.ReadString(body, "severity"),
            RiskToRightsAndFreedoms = reader.ReadString(body, "risk_to_rights_and_freedoms"),
            AffectedSubjectsCount = reader.ReadInt(body, "affected_subjects_count"),
            AffectedDataCategories = reader.ReadStringList(body, "affected_data_categories"),
            ContainmentMeasures = reader.ReadString(body, "containment_measures"),
            RemediationPlan = reader.ReadString(body, "remediation_plan"),
            AuthorityNotifiedAt = reader.ReadDate(body, "authority_notified_at"),
            AuthorityReferenceNumber = reader.ReadString(body, "authority_reference_number"),
            SubjectsNotifiedAt = reader.ReadDate(body, "subjects_notified_at"),
            Status = reader.ReadString(body, "status"),
        };
        return new DataBreachIncidentPayload(reader, command);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SaveDataBreachIncidentCommand> EnsureTypesAsync(IValidator<SaveDataBreachIncidentCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(Command, validator, cancellationToken);
}
