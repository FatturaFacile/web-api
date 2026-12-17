// <copyright file="QualityCapaPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Quality.Capa;
using FluentValidation;

namespace FatturaFacile.Api.Quality;

/// <summary>Reads the bodies of the corrective and preventive action routes.</summary>
public static class QualityCapaPayload
{
    /// <summary>Reads the body of a new action.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateCapaActionCommand> CreationAsync(JsonElement body, IValidator<CreateCapaActionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateCapaActionCommand
        {
            NonconformityId = reader.ReadGuid(body, "nonconformity_id"),
            Type = reader.ReadString(body, "type"),
            Title = reader.ReadString(body, "title"),
            Description = reader.ReadString(body, "description"),
            OwnerId = reader.ReadGuid(body, "owner_id"),
            DueDate = reader.ReadDateOnly(body, "due_date"),
            EffectivenessCheckDueDate = reader.ReadDateOnly(body, "effectiveness_check_due_date"),
            RootCauseAnalysisId = reader.ReadGuid(body, "root_cause_analysis_id"),
            VerificationCriteria = reader.ReadString(body, "verification_criteria"),
            VerificationDelayDays = reader.ReadInt(body, "verification_delay_days"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a change.</summary>
    /// <param name="id">The action.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateCapaActionCommand> ChangeAsync(Guid id, JsonElement body, IValidator<UpdateCapaActionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateCapaActionCommand
        {
            Id = id,
            Title = reader.ReadString(body, "title"),
            Description = reader.ReadString(body, "description"),
            OwnerId = reader.ReadGuid(body, "owner_id"),
            DueDate = reader.ReadDateOnly(body, "due_date"),
            EffectivenessCheckDueDate = reader.ReadDateOnly(body, "effectiveness_check_due_date"),
            RootCauseAnalysisId = reader.ReadGuid(body, "root_cause_analysis_id"),
            ImplementationNotes = reader.ReadString(body, "implementation_notes"),
            VerificationCriteria = reader.ReadString(body, "verification_criteria"),
            VerificationDelayDays = reader.ReadInt(body, "verification_delay_days"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a completion.</summary>
    /// <param name="id">The action.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CompleteCapaActionCommand> CompletionAsync(Guid id, JsonElement body, IValidator<CompleteCapaActionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CompleteCapaActionCommand
        {
            Id = id,
            EffectivenessCheckDueDate = reader.ReadDateOnly(body, "effectiveness_check_due_date"),
            ImplementationNotes = reader.ReadString(body, "implementation_notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of an effectiveness check.</summary>
    /// <param name="id">The action.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<VerifyCapaEffectivenessCommand> VerificationAsync(Guid id, JsonElement body, IValidator<VerifyCapaEffectivenessCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new VerifyCapaEffectivenessCommand
        {
            Id = id,
            Result = reader.ReadString(body, "result"),
            Notes = reader.ReadString(body, "notes"),
            RaiseFollowUp = reader.ReadBoolean(body, "raise_follow_up"),
            FollowUpDueDate = reader.ReadDateOnly(body, "follow_up_due_date"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a verification plan.</summary>
    /// <param name="id">The action.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ScheduleCapaVerificationCommand> ScheduleAsync(Guid id, JsonElement body, IValidator<ScheduleCapaVerificationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ScheduleCapaVerificationCommand
        {
            Id = id,
            EffectivenessCheckDueDate = reader.ReadDateOnly(body, "effectiveness_check_due_date"),
            VerificationDelayDays = reader.ReadInt(body, "verification_delay_days"),
            VerificationCriteria = reader.ReadString(body, "verification_criteria"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
