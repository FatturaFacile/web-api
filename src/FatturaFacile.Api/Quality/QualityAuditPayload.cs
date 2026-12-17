// <copyright file="QualityAuditPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Quality.Audits;
using FluentValidation;

namespace FatturaFacile.Api.Quality;

/// <summary>Reads the bodies of the audits.</summary>
public static class QualityAuditPayload
{
    /// <summary>Reads a new audit.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateAuditCommand> CreationAsync(JsonElement body, IValidator<CreateAuditCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateAuditCommand
        {
            Title = reader.ReadString(body, "title"),
            Scope = reader.ReadString(body, "scope"),
            AuditType = reader.ReadString(body, "audit_type"),
            PlannedDate = reader.ReadDateOnly(body, "planned_date"),
            LeadAuditorId = reader.ReadGuid(body, "lead_auditor_id"),
            Auditee = reader.ReadString(body, "auditee"),
            Checklist = Checklist(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the changes of an audit.</summary>
    /// <param name="id">The audit.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateAuditCommand> ChangeAsync(Guid id, JsonElement body, IValidator<UpdateAuditCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateAuditCommand
        {
            Id = id,
            Title = reader.ReadString(body, "title"),
            Scope = reader.ReadString(body, "scope"),
            AuditType = reader.ReadString(body, "audit_type"),
            PlannedDate = reader.ReadDateOnly(body, "planned_date"),
            LeadAuditorId = reader.ReadGuid(body, "lead_auditor_id"),
            Auditee = reader.ReadString(body, "auditee"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the summary of a completion.</summary>
    /// <param name="id">The audit.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CompleteAuditCommand> CompletionAsync(Guid id, JsonElement body, IValidator<CompleteAuditCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CompleteAuditCommand(id, reader.ReadString(body, "summary"));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the result of a checklist item.</summary>
    /// <param name="id">The audit.</param>
    /// <param name="itemId">The item.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordChecklistResultCommand> ResultAsync(Guid id, Guid itemId, JsonElement body, IValidator<RecordChecklistResultCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordChecklistResultCommand(id, itemId, reader.ReadString(body, "result"), reader.ReadString(body, "notes"));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new finding.</summary>
    /// <param name="id">The audit.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AddAuditFindingCommand> FindingAsync(Guid id, JsonElement body, IValidator<AddAuditFindingCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AddAuditFindingCommand
        {
            AuditId = id,
            Classification = reader.ReadString(body, "classification"),
            Description = reader.ReadString(body, "description"),
            ChecklistItemId = reader.ReadGuid(body, "checklist_item_id"),
            OwnerId = reader.ReadGuid(body, "owner_id"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static Optional<IReadOnlyList<AuditChecklistLine>?> Checklist(JsonFieldReader reader, JsonElement body)
    {
        var sent = reader.ReadArray(body, "checklist");
        if (sent.Value is not { } entries)
        {
            return default;
        }

        var lines = entries.Select((entry, index) =>
        {
            var key = "checklist." + index.ToString(CultureInfo.InvariantCulture);
            return new AuditChecklistLine(
                reader.ReadString(entry, "clause", key + ".clause").Value,
                reader.ReadString(entry, "requirement", key + ".requirement").Value);
        }).ToList();
        return new Optional<IReadOnlyList<AuditChecklistLine>?>(lines);
    }
}
