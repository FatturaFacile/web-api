// <copyright file="AiCognitivePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.AiCognitive.Settings;
using FatturaFacile.Application.AiCognitive.Suggestions;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.AiCognitive;

/// <summary>
/// Reads the JSON bodies of the AI cognitive layer, reporting values of the wrong type with the validation errors.
/// </summary>
public static class AiCognitivePayload
{
    private static readonly string[] ExtraFields = ["deployment", "embedding_deployment", "api_version"];

    /// <summary>Reads the setup of a provider.</summary>
    /// <param name="provider">The provider of the route.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ConfigureAiProviderCommand> ConfigureProviderAsync(string provider, JsonElement body, IValidator<ConfigureAiProviderCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ConfigureAiProviderCommand(provider)
        {
            IsEnabled = reader.ReadBoolean(body, "is_enabled"),
            IsDefault = reader.ReadBoolean(body, "is_default"),
            Label = reader.ReadString(body, "label"),
            Endpoint = reader.ReadString(body, "endpoint"),
            Model = reader.ReadString(body, "model"),
            LightModel = reader.ReadString(body, "light_model"),
            EmbeddingModel = reader.ReadString(body, "embedding_model"),
            ApiKey = reader.ReadString(body, "api_key"),
            Extra = ReadExtra(reader, body),
            MaxDataClassification = reader.ReadString(body, "max_data_classification"),
            PiiMaskingEnabled = reader.ReadBoolean(body, "pii_masking_enabled"),
            LatencySlaMs = reader.ReadInt(body, "latency_sla_ms"),
            MonthlyTokenBudget = reader.ReadDecimal(body, "monthly_token_budget"),
            RateLimitPerMinute = reader.ReadInt(body, "rate_limit_per_minute"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the policy of a workflow.</summary>
    /// <param name="workflow">The workflow of the route.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ConfigureAutomationRuleCommand> ConfigureRuleAsync(string workflow, JsonElement body, IValidator<ConfigureAutomationRuleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ConfigureAutomationRuleCommand(workflow)
        {
            IsEnabled = reader.ReadBoolean(body, "is_enabled"),
            AutoApproveEnabled = reader.ReadBoolean(body, "auto_approve_enabled"),
            AutoApproveMinConfidence = reader.ReadDecimal(body, "auto_approve_min_confidence"),
            MaxAutoAmount = reader.ReadDecimal(body, "max_auto_amount"),
            DataClassification = reader.ReadString(body, "data_classification"),
            PreferredProvider = reader.ReadString(body, "preferred_provider"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the text to extract a draft from.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ExtractSuggestionCommand> ExtractAsync(JsonElement body, IValidator<ExtractSuggestionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ExtractSuggestionCommand
        {
            Kind = reader.ReadString(body, "kind"),
            SourceType = reader.ReadString(body, "source_type"),
            Text = reader.ReadString(body, "text"),
            SourceReference = reader.ReadString(body, "source_reference"),
            Locale = reader.ReadString(body, "locale"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the approval of a suggestion.</summary>
    /// <param name="id">The suggestion.</param>
    /// <param name="body">The body, which may be empty.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ApproveSuggestionCommand> ApproveAsync(Guid id, JsonElement body, IValidator<ApproveSuggestionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ApproveSuggestionCommand(id)
        {
            EditedPayload = reader.ReadStructure(body, "edited_payload"),
            Feedback = reader.ReadString(body, "feedback"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the rejection of a suggestion.</summary>
    /// <param name="id">The suggestion.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RejectSuggestionCommand> RejectAsync(Guid id, JsonElement body, IValidator<RejectSuggestionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RejectSuggestionCommand(id) { Reason = reader.ReadString(body, "reason") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static Optional<IReadOnlyDictionary<string, string>?> ReadExtra(JsonFieldReader reader, JsonElement body)
    {
        var structure = reader.ReadStructure(body, "extra");
        if (structure.Value is not { } element)
        {
            return default;
        }

        var extra = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var field in ExtraFields)
        {
            if (reader.ReadString(element, field, "extra." + field).Value is { Length: > 0 } value)
            {
                extra[field] = value;
            }
        }

        return new Optional<IReadOnlyDictionary<string, string>?>(extra);
    }
}
