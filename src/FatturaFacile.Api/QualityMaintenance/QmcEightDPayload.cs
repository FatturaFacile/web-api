// <copyright file="QmcEightDPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.QualityMaintenance.EightD;
using FatturaFacile.Domain.Quality;
using FluentValidation;

namespace FatturaFacile.Api.QualityMaintenance;

/// <summary>Reads the bodies of the 8D requests.</summary>
public static class QmcEightDPayload
{
    /// <summary>Reads the header fields.</summary>
    /// <typeparam name="T">The command.</typeparam>
    /// <param name="reader">The reader.</param>
    /// <param name="body">The body.</param>
    /// <param name="command">The command to fill.</param>
    /// <returns>The filled command.</returns>
    public static T Header<T>(JsonFieldReader reader, JsonElement body, T command)
        where T : EightDHeaderFields
    {
        ArgumentNullException.ThrowIfNull(reader);
        ArgumentNullException.ThrowIfNull(command);
        return command with
        {
            Title = reader.ReadString(body, "title"),
            Kind = reader.ReadString(body, "kind"),
            LeaderId = reader.ReadGuid(body, "leader_id"),
            TargetDate = reader.ReadDateOnly(body, "target_date"),
        };
    }

    /// <summary>Reads a new report.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<OpenEightDReportCommand> OpeningAsync(JsonElement body, IValidator<OpenEightDReportCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = Header(reader, body, new OpenEightDReportCommand()) with
        {
            Origin = reader.ReadString(body, "origin"),
            NcrIds = Ids(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a change of the header.</summary>
    /// <param name="id">The report.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateEightDReportCommand> ChangeAsync(Guid id, JsonElement body, IValidator<UpdateEightDReportCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = Header(reader, body, new UpdateEightDReportCommand { Id = id }) with
        {
            Origin = reader.ReadString(body, "origin"),
            NcrIds = Ids(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the data of a discipline.</summary>
    /// <param name="id">The report.</param>
    /// <param name="discipline">The discipline.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveEightDDisciplineCommand> DisciplineAsync(Guid id, int discipline, JsonElement body, IValidator<SaveEightDDisciplineCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveEightDDisciplineCommand { Id = id, Discipline = discipline };
        command = discipline switch
        {
            1 => command with
            {
                LeaderId = reader.ReadGuid(body, "leader_id"),
                Members = Rows(reader, body, "members", (row, key) => new EightDTeamMember(
                    reader.ReadGuid(row, "user_id", key("user_id")).Value,
                    reader.ReadString(row, "role", key("role")).Value)),
            },
            2 => command with { Answers = Answers(reader, body) },
            3 => command with
            {
                Steps = Rows(reader, body, "actions", (row, key) => new EightDContainmentStep(
                    reader.ReadString(row, "description", key("description")).Value,
                    reader.ReadGuid(row, "responsible_id", key("responsible_id")).Value,
                    reader.ReadDateOnly(row, "due_date", key("due_date")).Value,
                    reader.ReadBoolean(row, "done", key("done")).Value)),
                EffectivenessVerified = reader.ReadBoolean(body, "effectiveness_verified"),
                VerifiedAt = reader.ReadDateOnly(body, "verified_at"),
            },
            4 => command with
            {
                WhyChain = [.. (reader.ReadArray(body, "why_chain").Value ?? []).Where(x => x.ValueKind == JsonValueKind.String).Select(x => x.GetString()!)],
                Ishikawa = Causes(reader, body),
                EscapePoint = reader.ReadString(body, "escape_point"),
            },
            5 or 6 => command with { Notes = reader.ReadString(body, "notes") },
            7 => command with
            {
                Items = Rows(reader, body, "items", (row, key) => new EightDPreventionItem(
                    reader.ReadString(row, "type", key("type")).Value,
                    reader.ReadString(row, "description", key("description")).Value,
                    reader.ReadBoolean(row, "done", key("done")).Value)),
            },
            _ => command with { RecognitionNotes = reader.ReadString(body, "recognition_notes") },
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new action.</summary>
    /// <param name="id">The report.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<AddEightDActionCommand> ActionAsync(Guid id, JsonElement body, IValidator<AddEightDActionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = ActionFields(reader, body, new AddEightDActionCommand { Id = id }) with
        {
            Discipline = reader.ReadInt(body, "discipline"),
            Type = reader.ReadString(body, "type"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a change of an action.</summary>
    /// <param name="id">The report.</param>
    /// <param name="actionId">The action.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateEightDActionCommand> ActionChangeAsync(Guid id, Guid actionId, JsonElement body, IValidator<UpdateEightDActionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = ActionFields(reader, body, new UpdateEightDActionCommand { Id = id, ActionId = actionId }) with
        {
            Status = reader.ReadString(body, "status"),
            Discipline = reader.ReadInt(body, "discipline"),
            Type = reader.ReadString(body, "type"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the completion of an action.</summary>
    /// <param name="id">The report.</param>
    /// <param name="actionId">The action.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<CompleteEightDActionCommand> ActionCompletionAsync(Guid id, Guid actionId, JsonElement body, IValidator<CompleteEightDActionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CompleteEightDActionCommand
        {
            Id = id,
            ActionId = actionId,
            EvidenceDocumentId = reader.ReadGuid(body, "evidence_document_id"),
            EvidenceNotes = reader.ReadString(body, "evidence_notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of an effectiveness check.</summary>
    /// <param name="id">The report.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<VerifyEightDEffectivenessCommand> VerificationAsync(Guid id, JsonElement body, IValidator<VerifyEightDEffectivenessCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new VerifyEightDEffectivenessCommand(id, reader.ReadString(body, "result"), reader.ReadString(body, "notes"));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the optional body of a closure.</summary>
    /// <param name="id">The report.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CloseEightDReportCommand> ClosureAsync(Guid id, JsonElement body, IValidator<CloseEightDReportCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var empty = body.ValueKind != JsonValueKind.Object;
        var command = new CloseEightDReportCommand(id, empty ? default : reader.ReadString(body, "recognition_notes"), empty ? default : reader.ReadString(body, "closure_notes"));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the optional body of a cancellation.</summary>
    /// <param name="id">The report.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CancelEightDReportCommand> CancellationAsync(Guid id, JsonElement body, IValidator<CancelEightDReportCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CancelEightDReportCommand(id, body.ValueKind == JsonValueKind.Object ? reader.ReadString(body, "reason") : default);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static T ActionFields<T>(JsonFieldReader reader, JsonElement body, T command)
        where T : EightDActionFields => command with
        {
            Title = reader.ReadString(body, "title"),
            Description = reader.ReadString(body, "description"),
            AssigneeId = reader.ReadGuid(body, "assignee_id"),
            TargetDate = reader.ReadDateOnly(body, "target_date"),
            EvidenceDocumentId = reader.ReadGuid(body, "evidence_document_id"),
            EvidenceNotes = reader.ReadString(body, "evidence_notes"),
        };

    private static Optional<IReadOnlyList<Guid>?> Ids(JsonFieldReader reader, JsonElement body)
    {
        var array = reader.ReadArray(body, "ncr_ids");
        if (!array.HasValue)
        {
            return default;
        }

        var ids = new List<Guid>();
        foreach (var value in array.Value ?? [])
        {
            // An entry that is not a UUID becomes the empty id, which matches no record.
            ids.Add(value.ValueKind == JsonValueKind.String && Guid.TryParse(value.GetString(), out var id) ? id : Guid.Empty);
        }

        return new Optional<IReadOnlyList<Guid>?>(ids);
    }

    private static List<T> Rows<T>(JsonFieldReader reader, JsonElement body, string name, Func<JsonElement, Func<string, string>, T> read)
    {
        var rows = reader.ReadArray(body, name).Value ?? [];
        var items = new List<T>(rows.Count);
        for (var index = 0; index < rows.Count; index++)
        {
            var row = rows[index].ValueKind == JsonValueKind.Object ? rows[index] : default;
            var prefix = name + "." + index.ToString(CultureInfo.InvariantCulture) + ".";
            items.Add(read(row, field => prefix + field));
        }

        return items;
    }

    private static List<string> Strings(JsonElement value)
    {
        var items = new List<string>();
        var count = value.ValueKind == JsonValueKind.Array ? value.GetArrayLength() : 0;
        for (var index = 0; index < count; index++)
        {
            if (value[index].ValueKind == JsonValueKind.String)
            {
                items.Add(value[index].GetString()!);
            }
        }

        return items;
    }

    private static Dictionary<string, string?> Answers(JsonFieldReader reader, JsonElement body) =>
        QualityVocabulary.FiveWTwoH.ToDictionary(x => x, x => reader.ReadString(body, x).Value, StringComparer.Ordinal);

    private static Dictionary<string, IReadOnlyList<string>> Causes(JsonFieldReader reader, JsonElement body)
    {
        var causes = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        foreach (var (category, value) in reader.ReadObject(body, "ishikawa").Value ?? new Dictionary<string, JsonElement>(StringComparer.Ordinal))
        {
            causes[category] = Strings(value);
        }

        return causes;
    }
}
