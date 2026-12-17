// <copyright file="RcaContentValidation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Quality;
using FluentValidation.Results;

namespace FatturaFacile.Application.Quality.Analyses;

/// <summary>Validates the method specific content of a root cause analysis.</summary>
public static class RcaContentValidation
{
    /// <summary>Collects the failures of a content document.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="method">The analysis method.</param>
    /// <param name="content">The content sent, if any.</param>
    public static void Check(ICollection<ValidationFailure> failures, string method, JsonElement? content)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(method);
        if (string.Equals(method, QualityVocabulary.FiveWhys, StringComparison.Ordinal))
        {
            FiveWhys(failures, content);
        }
        else if (string.Equals(method, QualityVocabulary.Ishikawa, StringComparison.Ordinal))
        {
            Ishikawa(failures, content);
        }
        else if (string.Equals(method, QualityVocabulary.EightD, StringComparison.Ordinal))
        {
            EightD(failures, content);
        }
    }

    private static void Required(ICollection<ValidationFailure> failures, string path) =>
        ContractRules.Add(failures, path, $"The {path} field is required.");

    private static void Invalid(ICollection<ValidationFailure> failures, string path) =>
        ContractRules.Add(failures, path, $"The {path} field is invalid.");

    private static JsonElement? Member(JsonElement? parent, string name) =>
        parent is { ValueKind: JsonValueKind.Object } value && value.TryGetProperty(name, out var found) && found.ValueKind != JsonValueKind.Null
            ? found
            : null;

    private static void Text(ICollection<ValidationFailure> failures, string path, JsonElement? value, int max, bool required = false)
    {
        if (value is not { } found || (found.ValueKind == JsonValueKind.String && string.IsNullOrWhiteSpace(found.GetString())))
        {
            if (required)
            {
                Required(failures, path);
            }

            return;
        }

        if (found.ValueKind != JsonValueKind.String || found.GetString()!.Length > max)
        {
            ContractRules.Add(failures, path, $"The {path} field must be a string of at most {max.ToString(CultureInfo.InvariantCulture)} characters.");
        }
    }

    private static void Flag(ICollection<ValidationFailure> failures, string path, JsonElement? value)
    {
        if (value is { ValueKind: not (JsonValueKind.True or JsonValueKind.False) })
        {
            Invalid(failures, path);
        }
    }

    private static List<JsonElement> Items(ICollection<ValidationFailure> failures, string path, JsonElement? value, int max)
    {
        if (value is not { } found)
        {
            return [];
        }

        if (found.ValueKind != JsonValueKind.Array || found.GetArrayLength() > max)
        {
            ContractRules.Add(failures, path, $"The {path} field must be an array of at most {max.ToString(CultureInfo.InvariantCulture)} items.");
            return [];
        }

        var items = new List<JsonElement>(found.GetArrayLength());
        for (var index = 0; index < found.GetArrayLength(); index++)
        {
            items.Add(found[index]);
        }

        return items;
    }

    private static void Each(ICollection<ValidationFailure> failures, string path, JsonElement? value, int max, Action<string, JsonElement> check)
    {
        var items = Items(failures, path, value, max);
        for (var index = 0; index < items.Count; index++)
        {
            var key = path + "." + index.ToString(CultureInfo.InvariantCulture);
            if (items[index].ValueKind == JsonValueKind.Object)
            {
                check(key, items[index]);
            }
            else
            {
                Invalid(failures, key);
            }
        }
    }

    private static void Strings(ICollection<ValidationFailure> failures, string path, JsonElement? value, int maxItems, int maxLength)
    {
        var items = Items(failures, path, value, maxItems);
        for (var index = 0; index < items.Count; index++)
        {
            Text(failures, path + "." + index.ToString(CultureInfo.InvariantCulture), items[index], maxLength, required: true);
        }
    }

    private static void FiveWhys(ICollection<ValidationFailure> failures, JsonElement? content)
    {
        var whys = Member(content, "whys");
        if (whys is not { } list || (list.ValueKind == JsonValueKind.Array && list.GetArrayLength() == 0))
        {
            Required(failures, "content.whys");
            return;
        }

        Each(failures, "content.whys", list, 10, (key, why) =>
        {
            Text(failures, key + ".question", Member(why, "question"), 500);
            Text(failures, key + ".answer", Member(why, "answer"), 1000, required: true);
        });
    }

    private static void Ishikawa(ICollection<ValidationFailure> failures, JsonElement? content)
    {
        if (Member(content, "categories") is not { ValueKind: JsonValueKind.Object } categories || string.Equals(categories.GetRawText(), "{}", StringComparison.Ordinal))
        {
            Required(failures, "content.categories");
            return;
        }

        foreach (var category in categories.Deserialize<Dictionary<string, JsonElement>>()!)
        {
            var path = "content.categories." + category.Key;
            if (!QualityVocabulary.IshikawaCategories.Contains(category.Key, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "content.categories", "Use only the categories man, machine, method, material, measurement and environment.");
                continue;
            }

            Each(failures, path, category.Value, 30, (key, cause) =>
            {
                Text(failures, key + ".text", Member(cause, "text"), 500, required: true);
                Strings(failures, key + ".sub_causes", Member(cause, "sub_causes"), 20, 500);
            });
        }
    }

    private static void EightD(ICollection<ValidationFailure> failures, JsonElement? content)
    {
        if (content is not { ValueKind: JsonValueKind.Object } document || string.Equals(document.GetRawText(), "{}", StringComparison.Ordinal))
        {
            Required(failures, "content");
            return;
        }

        var team = Member(document, "d1");
        Text(failures, "content.d1.leader", Member(team, "leader"), 190);
        Text(failures, "content.d1.sponsor", Member(team, "sponsor"), 190);
        Each(failures, "content.d1.members", Member(team, "members"), 30, (key, member) =>
        {
            Text(failures, key + ".name", Member(member, "name"), 190, required: true);
            Text(failures, key + ".role", Member(member, "role"), 190);
        });

        var description = Member(document, "d2");
        foreach (var key in QualityVocabulary.FiveWTwoH)
        {
            Text(failures, "content.d2." + key, Member(description, key), 1000);
        }

        Each(failures, "content.d3.actions", Member(Member(document, "d3"), "actions"), 30, (key, action) =>
        {
            Text(failures, key + ".description", Member(action, "description"), 1000, required: true);
            Text(failures, key + ".owner", Member(action, "owner"), 190);
            Flag(failures, key + ".verified", Member(action, "verified"));
        });

        LaterDisciplines(failures, document);
    }

    private static void LaterDisciplines(ICollection<ValidationFailure> failures, JsonElement document)
    {
        var cause = Member(document, "d4");
        Text(failures, "content.d4.root_cause", Member(cause, "root_cause"), 2000);
        Text(failures, "content.d4.escape_point", Member(cause, "escape_point"), 2000);
        foreach (var item in Items(failures, "content.d4.analysis_ids", Member(cause, "analysis_ids"), 10))
        {
            if (item.ValueKind != JsonValueKind.String || !item.TryGetGuid(out _))
            {
                Invalid(failures, "content.d4.analysis_ids");
            }
        }

        Strings(failures, "content.d5.selected_actions", Member(Member(document, "d5"), "selected_actions"), 30, 1000);
        var implementation = Member(document, "d6");
        Text(failures, "content.d6.implementation", Member(implementation, "implementation"), 2000);
        Text(failures, "content.d6.validation", Member(implementation, "validation"), 2000);
        Each(failures, "content.d7.measures", Member(Member(document, "d7"), "measures"), 30, (key, measure) =>
        {
            var type = Member(measure, "type");
            if (type is not { ValueKind: JsonValueKind.String } named || !QualityVocabulary.MeasureTypes.Contains(named.GetString(), StringComparer.Ordinal))
            {
                Invalid(failures, key + ".type");
            }

            Text(failures, key + ".description", Member(measure, "description"), 1000, required: true);
        });

        var closure = Member(document, "d8");
        Text(failures, "content.d8.recognition", Member(closure, "recognition"), 2000);
        Text(failures, "content.d8.signed_off_by", Member(closure, "signed_off_by"), 190);
        Flag(failures, "content.d8.closed", Member(closure, "closed"));
    }
}
