// <copyright file="SurveyPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.CustomerSatisfaction;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.CustomerSatisfaction;
using FluentValidation;

namespace FatturaFacile.Api.CustomerSatisfaction;

/// <summary>
/// Reads the request bodies of the customer satisfaction endpoints, reporting wrong JSON types per field.
/// </summary>
public static class SurveyPayload
{
    private static readonly JsonSerializerOptions SnakeCase = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Reads a survey rule.</summary>
    /// <param name="id">The rule to change; null to create.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveSurveyTemplateCommand> TemplateAsync(
        Guid? id,
        JsonElement body,
        IValidator<SaveSurveyTemplateCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveSurveyTemplateCommand
        {
            Id = id,
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Description = reader.ReadString(body, "description"),
            SurveyType = reader.ReadString(body, "survey_type"),
            TriggerEvent = reader.ReadString(body, "trigger_event"),
            TriggerFilters = Structure<SurveyTriggerFilters>(reader, body, "trigger_filters"),
            Priority = reader.ReadInt(body, "priority"),
            Channels = reader.ReadStringList(body, "channels"),
            DelayHours = reader.ReadInt(body, "delay_hours"),
            CooldownDays = reader.ReadInt(body, "cooldown_days"),
            DetractorThreshold = reader.ReadInt(body, "detractor_threshold"),
            SlaHours = reader.ReadInt(body, "sla_hours"),
            AllowVoiceComment = reader.ReadBoolean(body, "allow_voice_comment"),
            Messages = Structure<Dictionary<string, SurveyMessageText>>(reader, body, "messages"),
            FollowUpConfig = Structure<Dictionary<string, Dictionary<string, string>>>(reader, body, "follow_up_config"),
            Dimensions = Structure<SurveyDimensions>(reader, body, "dimensions"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a status change.</summary>
    /// <param name="id">The case.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<TransitionRecoveryCaseCommand> TransitionAsync(
        Guid id,
        JsonElement body,
        IValidator<TransitionRecoveryCaseCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new TransitionRecoveryCaseCommand(
            id,
            reader.ReadString(body, "status").Value,
            reader.ReadString(body, "root_cause_code").Value,
            reader.ReadString(body, "resolution_summary").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the owners of a case.</summary>
    /// <param name="id">The case.</param>
    /// <param name="body">The body.</param>
    /// <returns>The command.</returns>
    public static AssignRecoveryCaseCommand Assign(Guid id, JsonElement body)
    {
        var reader = new JsonFieldReader();
        return new AssignRecoveryCaseCommand(
            id,
            reader.ReadGuid(body, "assigned_account_manager_id").Value,
            reader.ReadGuid(body, "assigned_support_lead_id").Value);
    }

    /// <summary>Reads a reported event.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<TriggerSurveyCommand> TriggerAsync(JsonElement body, IValidator<TriggerSurveyCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new TriggerSurveyCommand
        {
            Event = reader.ReadString(body, "event").Value,
            CustomerId = reader.ReadGuid(body, "customer_id").Value,
            SourceEntityType = reader.ReadString(body, "source_entity_type").Value,
            SourceEntityId = reader.ReadGuid(body, "source_entity_id").Value,
            Locale = reader.ReadString(body, "locale").Value,
            Dimensions = Structure<SurveyEventFacts>(reader, body, "dimensions").Value ?? new SurveyEventFacts(),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static Optional<T?> Structure<T>(JsonFieldReader reader, JsonElement body, string name)
        where T : class
    {
        var raw = reader.ReadStructure(body, name);
        if (!raw.HasValue)
        {
            return default;
        }

        if (raw.Value is not { } element || (element.ValueKind == JsonValueKind.Array && element.GetArrayLength() == 0))
        {
            return new Optional<T?>(value: null);
        }

        try
        {
            return new Optional<T?>(element.Deserialize<T>(SnakeCase));
        }
        catch (JsonException)
        {
            throw RequestValidationException.ForField(name, $"The {name.Replace('_', ' ')} field is invalid.");
        }
    }
}
