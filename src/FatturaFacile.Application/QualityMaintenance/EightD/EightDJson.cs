// <copyright file="EightDJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Domain.Quality;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>Writes the JSON data of the disciplines.</summary>
public static class EightDJson
{
    /// <summary>Writes the team of D1.</summary>
    /// <param name="leaderId">The leader.</param>
    /// <param name="members">The members.</param>
    /// <returns>The JSON.</returns>
    public static string Team(Guid? leaderId, IEnumerable<EightDTeamMember> members) =>
        Write(("leader_id", leaderId), ("members", members.Select(x => Map(("user_id", x.UserId), ("role", x.Role))).ToList()));

    /// <summary>Changes the leader of the team of D1, keeping the members.</summary>
    /// <param name="current">The current JSON.</param>
    /// <param name="leaderId">The leader.</param>
    /// <returns>The JSON.</returns>
    public static string WithLeader(string? current, Guid? leaderId)
    {
        var data = Read(current);
        data["leader_id"] = leaderId;
        data["members"] ??= new JsonArray();
        return data.ToJsonString();
    }

    /// <summary>Writes the problem description of D2; every question is present.</summary>
    /// <param name="answers">The answers by question.</param>
    /// <returns>The JSON.</returns>
    public static string Problem(IReadOnlyDictionary<string, string?> answers)
    {
        ArgumentNullException.ThrowIfNull(answers);
        return JsonSerializer.Serialize(QualityVocabulary.FiveWTwoH.ToDictionary(x => x, x => answers.GetValueOrDefault(x), StringComparer.Ordinal));
    }

    /// <summary>Writes the containment of D3.</summary>
    /// <param name="actions">The actions.</param>
    /// <param name="verified">Whether the effectiveness was verified.</param>
    /// <param name="verifiedAt">When it was verified.</param>
    /// <returns>The JSON.</returns>
    public static string Containment(IEnumerable<EightDContainmentStep> actions, bool verified, DateOnly? verifiedAt) =>
        Write(
            ("actions", actions.Select(x => Map(("description", x.Description), ("responsible_id", x.ResponsibleId), ("due_date", x.DueDate), ("done", x.Done))).ToList()),
            ("effectiveness_verified", verified),
            ("verified_at", verifiedAt));

    /// <summary>Writes the root cause of D4; blank whys are dropped and every Ishikawa category is present.</summary>
    /// <param name="whys">The why chain.</param>
    /// <param name="ishikawa">The causes by category.</param>
    /// <param name="escapePoint">The escape point.</param>
    /// <returns>The JSON.</returns>
    public static string RootCause(IEnumerable<string> whys, IReadOnlyDictionary<string, IReadOnlyList<string>> ishikawa, string? escapePoint)
    {
        ArgumentNullException.ThrowIfNull(whys);
        ArgumentNullException.ThrowIfNull(ishikawa);
        return Write(
            ("why_chain", whys.Select(x => x.Trim()).Where(x => x.Length > 0).ToList()),
            ("ishikawa", QualityVocabulary.IshikawaCategories.ToDictionary(x => x, x => ishikawa.GetValueOrDefault(x) ?? [], StringComparer.Ordinal)),
            ("escape_point", escapePoint));
    }

    /// <summary>Writes the prevention list of D7.</summary>
    /// <param name="items">The items.</param>
    /// <returns>The JSON.</returns>
    public static string Prevention(IEnumerable<EightDPreventionItem> items) =>
        Write(("items", items.Select(x => Map(("type", x.Type), ("description", x.Description), ("done", x.Done))).ToList()));

    /// <summary>Sets the recognition notes of D8, keeping the sign-off.</summary>
    /// <param name="current">The current JSON.</param>
    /// <param name="notes">The notes.</param>
    /// <returns>The JSON.</returns>
    public static string Closure(string? current, string? notes)
    {
        var data = Read(current);
        data["recognition_notes"] = notes;
        return data.ToJsonString();
    }

    private static JsonObject Read(string? json) => json is null ? [] : JsonNode.Parse(json)!.AsObject();

    private static Dictionary<string, object?> Map(params (string Key, object? Value)[] pairs) =>
        pairs.ToDictionary(x => x.Key, x => x.Value, StringComparer.Ordinal);

    private static string Write(params (string Key, object? Value)[] pairs) => JsonSerializer.Serialize(Map(pairs));
}
