// <copyright file="SafeQueryTranslator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Application.AiCognitive.Suggestions;
using FatturaFacile.Domain.AiCognitive;

namespace FatturaFacile.Application.AiCognitive.Copilot;

/// <summary>
/// Natural language analytics without model-written SQL (Laravel "SafeQueryTranslatorService"). The model only chooses an entity, fields,
/// filters and metrics from the closed registry of <see cref="IGovernedQueryExecutor"/>; the structured query is then run by the governed
/// executor. Relative dates ("overdue by more than 15 days") are turned into concrete dates here, by code, not by the model.
/// </summary>
/// <param name="gateway">The model gateway.</param>
/// <param name="executor">The governed executor.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="clock">The clock.</param>
public sealed class SafeQueryTranslator(IAiProviderGateway gateway, IGovernedQueryExecutor executor, ICurrentUserService currentUser, IDateTimeProvider clock)
{
    /// <summary>The most rows a query may return.</summary>
    public const int MaxRows = 200;

    /// <summary>The rows of a query that gives no limit.</summary>
    public const int DefaultRows = 50;

    /// <summary>The most days a relative date may reach back.</summary>
    public const int MaxRelativeDays = 3650;

    private const int MaxAnswerTokens = 600;

    private const int MaxExplanation = 500;

    private static readonly string[] QueryKeys = ["entity", "select", "filters", "metrics", "dimensions", "order_by", "limit", "chart"];

    /// <summary>Keeps only the keys of the query language and resolves the relative date into a filter.</summary>
    /// <param name="spec">The specification the model returned.</param>
    /// <param name="today">The current day.</param>
    /// <returns>The query to run.</returns>
    public static JsonObject Clean(JsonObject spec, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(spec);
#pragma warning disable IDE0028 // JsonObject and JsonArray are not collection expression targets.
        var query = new JsonObject();
        foreach (var key in QueryKeys.Where(spec.ContainsKey))
        {
            query[key] = spec[key]?.DeepClone();
        }

        var filters = new JsonArray();
        if (query["filters"] is JsonArray given)
        {
            foreach (var filter in given.OfType<JsonObject>())
            {
                filters.Add(filter.DeepClone());
            }
        }

        if (spec["relative_dates"] is JsonObject relative && AiNode.Text(relative["field"]) is { } field && AiNode.Number(relative["older_than_days"]) is { } days)
        {
            var back = Math.Max(0, Math.Min(MaxRelativeDays, (int)days));
            filters.Add(new JsonObject
            {
                ["field"] = field,
                ["op"] = "lt",
                ["value"] = today.AddDays(-back).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            });
        }

        query["filters"] = filters;
#pragma warning restore IDE0028
        query["limit"] = Math.Max(1, Math.Min(Limit(query["limit"]), MaxRows));
        return query;
    }

    /// <summary>Answers an analytics question.</summary>
    /// <param name="question">The question.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query and its data.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">The question cannot be turned into a permitted query.</exception>
    public Task<AnalyticsAnswer> AnswerAsync(string question, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(question);
        return AnswerCoreAsync(question, cancellationToken);
    }

    private static int Limit(JsonNode? node) => node is null ? DefaultRows : WholeNumber(AiNode.Number(node));

    private static int WholeNumber(decimal? number) => number is { } value ? (int)Math.Max(0m, Math.Min(value, int.MaxValue)) : 0;

    private static string Catalogue(IReadOnlyList<GovernedEntity> entities) =>
        string.Join('\n', entities.Select(e => $"{e.Key} ({e.Description}): " + string.Join(", ", e.Fields.Select(f => $"{f.Key}:{f.Value}"))));

    private async Task<AnalyticsAnswer> AnswerCoreAsync(string question, CancellationToken cancellationToken)
    {
        if (executor.Entities.Count == 0)
        {
            throw AiCognitiveErrors.RefusedQuery("The data registry of the copilot is not available in this API yet.");
        }

        var text = PromptLibrary.Defuse(PromptSanitizer.Prompt(question));
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var request = new AiCompletionRequest(
            AiTaskTypes.QueryTranslation,
            PromptLibrary.SystemPrompt("query.translate") + "\nENTITIES:\n" + Catalogue(executor.Entities) + "\nToday is " + today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ".",
            "<user_question>\n" + text + "\n</user_question>",
            DataClassifications.Internal,
            currentUser.UserId,
            MaxTokens: MaxAnswerTokens,
            ExpectJson: true);
        var result = await gateway.CompleteAsync(request, cancellationToken).ConfigureAwait(false);
        var spec = result.Json() ?? throw AiCognitiveErrors.RefusedQuery("The question could not be understood. Rephrase it.");
        var explanation = AiNode.Text(spec["explanation"]) is { } said ? AiText.Truncate(said, MaxExplanation) : null;
        var query = Clean(spec, today);
        var outcome = await executor.ExecuteAsync(query, cancellationToken).ConfigureAwait(false);
        return new AnalyticsAnswer(query, explanation, outcome);
    }
}
