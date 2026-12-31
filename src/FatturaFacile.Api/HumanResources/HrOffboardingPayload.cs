// <copyright file="HrOffboardingPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.HumanResources.Offboarding;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.HumanResources;

/// <summary>Reads the request bodies of the offboarding templates, checklists and exit interviews.</summary>
public static class HrOffboardingPayload
{
    /// <summary>Reads the body of <see cref="CreateOffboardingTemplateCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateOffboardingTemplateCommand> TemplateAsync(JsonElement body, IValidator<CreateOffboardingTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateOffboardingTemplateCommand { Name = reader.ReadString(body, "name"), Tasks = Tasks(reader, body) };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="UpdateOffboardingTemplateCommand"/>.</summary>
    /// <param name="id">The template.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateOffboardingTemplateCommand> TemplateChangeAsync(Guid id, JsonElement body, IValidator<UpdateOffboardingTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateOffboardingTemplateCommand { Id = id, Name = reader.ReadString(body, "name"), Tasks = Tasks(reader, body) };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="StartOffboardingCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<StartOffboardingCommand> StartAsync(JsonElement body, IValidator<StartOffboardingCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new StartOffboardingCommand { EmployeeId = reader.ReadGuid(body, "employee_id"), TemplateId = reader.ReadGuid(body, "template_id") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="RecordExitInterviewCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordExitInterviewCommand> InterviewAsync(JsonElement body, IValidator<RecordExitInterviewCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordExitInterviewCommand
        {
            EmployeeId = reader.ReadGuid(body, "employee_id"),
            InterviewerEmployeeId = reader.ReadGuid(body, "interviewer_employee_id"),
            ConductedOn = reader.ReadDateOnly(body, "conducted_on"),
            ReasonCode = reader.ReadString(body, "reason_code"),
            WouldRecommend = reader.ReadBoolean(body, "would_recommend"),
            EligibleForRehire = reader.ReadBoolean(body, "eligible_for_rehire"),
            SatisfactionRating = reader.ReadInt(body, "satisfaction_rating"),
            Feedback = reader.ReadString(body, "feedback"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static Optional<IReadOnlyList<OffboardingTaskInput>?> Tasks(JsonFieldReader reader, JsonElement body)
    {
        var items = reader.ReadArray(body, "tasks");
        if (!items.HasValue)
        {
            return default;
        }

        // A null list is a sent value, which the validator refuses
        return items.Value is { } elements
            ? new Optional<IReadOnlyList<OffboardingTaskInput>?>([.. elements.Select((item, index) => TaskOf(reader, item, index))])
            : new Optional<IReadOnlyList<OffboardingTaskInput>?>(value: null);
    }

    private static OffboardingTaskInput TaskOf(JsonFieldReader reader, JsonElement item, int index)
    {
        var path = string.Create(CultureInfo.InvariantCulture, $"tasks.{index}.");
        return new OffboardingTaskInput(
            reader.ReadString(item, "title", path + "title"),
            reader.ReadString(item, "code", path + "code"),
            reader.ReadInt(item, "due_after_days", path + "due_after_days"));
    }
}
