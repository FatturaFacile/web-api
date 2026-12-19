// <copyright file="RecruitingPipelineConfig.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Reads and writes the stage switches of a company, which are stored as a JSON object keyed by stage.</summary>
public static class RecruitingPipelineConfig
{
    /// <summary>Lists the seven stages in pipeline order, the switches of the company merged over the defaults.</summary>
    /// <param name="pipeline">The JSON of the switches, or <see langword="null"/> when the company has none.</param>
    /// <returns>The stages.</returns>
    public static IReadOnlyList<PipelineStageSettingDto> Stages(string? pipeline)
    {
        var root = Parse(pipeline);
        return
        [
            .. ApplicationStages.All.Select(stage =>
            {
                var config = root[stage] as JsonObject;
                return new PipelineStageSettingDto
                {
                    Stage = stage,
                    Enabled = RecruitingStageSwitches.IsEnabled(pipeline, stage),
                    AutoEmail = Flag(config, "auto_email") ?? RecruitingTexts.AutoEmail(stage),
                    Labels = Labels(stage, config),
                };
            }),
        ];
    }

    /// <summary>Merges the stages sent over the switches stored.</summary>
    /// <param name="pipeline">The JSON stored, or <see langword="null"/>.</param>
    /// <param name="updates">The stages sent.</param>
    /// <returns>The JSON to store.</returns>
    public static string Apply(string? pipeline, IEnumerable<PipelineStageInput> updates)
    {
        ArgumentNullException.ThrowIfNull(updates);
        var root = Parse(pipeline);
        foreach (var update in updates)
        {
            var stage = update.Stage.Value!;
            var config = root[stage] as JsonObject ?? [];
            if (update.Enabled.HasValue)
            {
                config["enabled"] = !ApplicationStages.Configurable.Contains(stage, StringComparer.Ordinal) || update.Enabled.Value == true;
            }

            if (update.AutoEmail.HasValue)
            {
                config["auto_email"] = update.AutoEmail.Value == true;
            }

            if (update.Labels.HasValue)
            {
                var labels = new JsonObject();
                foreach (var locale in RecruitingLocales.All)
                {
                    if (update.Labels.Value?.GetValueOrDefault(locale) is { } label)
                    {
                        labels[locale] = label;
                    }
                }

                config["labels"] = labels;
            }

            root[stage] = config;
        }

        return root.ToJsonString();
    }

    private static JsonObject Parse(string? pipeline)
    {
        if (string.IsNullOrWhiteSpace(pipeline))
        {
            return [];
        }

        try
        {
            return JsonNode.Parse(pipeline) as JsonObject ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    private static bool? Flag(JsonObject? config, string name) =>
        config?[name] is JsonValue value && value.TryGetValue<bool>(out var flag) ? flag : null;

    private static Dictionary<string, string> Labels(string stage, JsonObject? config)
    {
        var labels = RecruitingLocales.All.ToDictionary(x => x, x => RecruitingTexts.StageLabel(stage, x), StringComparer.Ordinal);
        if (config?["labels"] is JsonObject custom)
        {
            foreach (var locale in RecruitingLocales.All)
            {
                if (custom[locale] is JsonValue value && value.TryGetValue<string>(out var label) && !string.IsNullOrWhiteSpace(label))
                {
                    labels[locale] = label;
                }
            }
        }

        return labels;
    }
}
