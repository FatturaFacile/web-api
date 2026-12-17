// <copyright file="QualityEightDPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Quality.EightD;
using FatturaFacile.Domain.Quality;
using FluentValidation;

namespace FatturaFacile.Api.Quality;

/// <summary>Reads the bodies of the 8D routes of the quality module.</summary>
public static class QualityEightDPayload
{
    /// <summary>Reads an opening.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<OpenQualityEightDCommand> OpeningAsync(JsonElement body, IValidator<OpenQualityEightDCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var ids = reader.ReadStringList(body, "ncr_ids");
        var command = Content(reader, body, new OpenQualityEightDCommand()) with
        {
            NcrIds = ids.HasValue ? new Optional<IReadOnlyList<Guid>?>(Ids(ids.Value)) : default,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a change.</summary>
    /// <param name="id">The investigation.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateQualityEightDCommand> ChangeAsync(Guid id, JsonElement body, IValidator<UpdateQualityEightDCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(Content(reader, body, new UpdateQualityEightDCommand { Id = id }), validator, cancellationToken);
    }

    /// <summary>Reads an NCR link.</summary>
    /// <param name="id">The investigation.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<LinkQualityEightDNcrCommand> LinkAsync(Guid id, JsonElement body, IValidator<LinkQualityEightDNcrCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new LinkQualityEightDNcrCommand(id, reader.ReadGuid(body, "ncr_id")), validator, cancellationToken);
    }

    /// <summary>Reads a new task.</summary>
    /// <param name="id">The investigation.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AddQualityEightDActionCommand> ActionAsync(Guid id, JsonElement body, IValidator<AddQualityEightDActionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AddQualityEightDActionCommand(
            id,
            reader.ReadString(body, "kind"),
            reader.ReadString(body, "description"),
            reader.ReadGuid(body, "assignee_id"),
            reader.ReadDateOnly(body, "due_date"));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a task change.</summary>
    /// <param name="id">The investigation.</param>
    /// <param name="actionId">The task.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateQualityEightDActionCommand> ActionChangeAsync(
        Guid id,
        Guid actionId,
        JsonElement body,
        IValidator<UpdateQualityEightDActionCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateQualityEightDActionCommand(
            id,
            actionId,
            reader.ReadString(body, "description"),
            reader.ReadGuid(body, "assignee_id"),
            reader.ReadDateOnly(body, "due_date"),
            reader.ReadString(body, "status"),
            reader.ReadString(body, "evidence_notes"));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a verification.</summary>
    /// <param name="id">The investigation.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<VerifyQualityEightDCommand> VerificationAsync(Guid id, JsonElement body, IValidator<VerifyQualityEightDCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new VerifyQualityEightDCommand(id, reader.ReadString(body, "outcome"), reader.ReadString(body, "notes"));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Parses the ids; an entry that is not a UUID becomes the empty id, which matches no record.</summary>
    /// <param name="values">The texts.</param>
    /// <returns>The ids.</returns>
    private static List<Guid> Ids(IReadOnlyList<string>? values) =>
        [.. (values ?? []).Select(x => Guid.TryParse(x, out var id) ? id : Guid.Empty)];

    private static T Content<T>(JsonFieldReader reader, JsonElement body, T command)
        where T : QualityEightDContent
    {
        var team = reader.ReadStringList(body, "team_member_ids");
        var problem = reader.ReadObject(body, "problem_description");
        var causes = reader.ReadObject(body, "ishikawa");
        var whys = reader.ReadArray(body, "five_whys");
        return command with
        {
            Title = reader.ReadString(body, "title"),
            LeadOwnerId = reader.ReadGuid(body, "lead_owner_id"),
            TeamMemberIds = team.HasValue ? new Optional<IReadOnlyList<Guid>?>(Ids(team.Value)) : default,
            ProblemDescription = problem.HasValue
                ? new Optional<IReadOnlyDictionary<string, string?>?>(QualityVocabulary.FiveWTwoH.ToDictionary(
                    x => x,
                    x => problem.Value?.GetValueOrDefault(x) is { ValueKind: JsonValueKind.String } answer ? answer.GetString() : null,
                    StringComparer.Ordinal))
                : default,
            FiveWhys = whys.HasValue
                ? new Optional<IReadOnlyList<QualityEightDFiveWhy>?>([.. (whys.Value ?? []).Select(x => new QualityEightDFiveWhy(Text(x, "why"), Text(x, "answer")))])
                : default,
            Ishikawa = causes.HasValue
                ? new Optional<IReadOnlyDictionary<string, IReadOnlyList<string>>?>(
                    (causes.Value ?? new Dictionary<string, JsonElement>(StringComparer.Ordinal)).ToDictionary(x => x.Key, x => (IReadOnlyList<string>)Texts(x.Value), StringComparer.Ordinal))
                : default,
            RootCauseSummary = reader.ReadString(body, "root_cause_summary"),
            EscapePoint = reader.ReadString(body, "escape_point"),
            ImplementationNotes = reader.ReadString(body, "implementation_notes"),
            ValidationNotes = reader.ReadString(body, "validation_notes"),
            SystemicNotes = reader.ReadString(body, "systemic_notes"),
            EffectivenessCheckDate = reader.ReadDateOnly(body, "effectiveness_check_date"),
        };
    }

    private static string Text(JsonElement row, string name) =>
        row.ValueKind == JsonValueKind.Object && row.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString()! : string.Empty;

    private static List<string> Texts(JsonElement value)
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
}
