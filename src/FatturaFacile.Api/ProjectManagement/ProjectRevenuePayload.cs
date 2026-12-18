// <copyright file="ProjectRevenuePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ProjectManagement.Closing;
using FatturaFacile.Application.ProjectManagement.Recognition;
using FatturaFacile.Application.ProjectManagement.Retainer;
using FatturaFacile.Application.ProjectManagement.Wip;
using FluentValidation;

namespace FatturaFacile.Api.ProjectManagement;

/// <summary>Reads the bodies of the retainer, revenue recognition, work in progress valuation and closure routes.</summary>
public static class ProjectRevenuePayload
{
    /// <summary>Reads a top-up of the retainer.</summary>
    /// <param name="id">The project.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<TopUpRetainerCommand> TopUpAsync(Guid id, JsonElement body, IValidator<TopUpRetainerCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new TopUpRetainerCommand
        {
            ProjectId = id,
            Hours = reader.ReadDecimal(body, "hours"),
            Amount = reader.ReadDecimal(body, "amount"),
            Date = reader.ReadDateOnly(body, "date"),
            Note = reader.ReadString(body, "note"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a consumption of the retainer.</summary>
    /// <param name="id">The project.</param>
    /// <param name="body">The optional body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ConsumeRetainerCommand> ConsumeAsync(Guid id, JsonElement? body, IValidator<ConsumeRetainerCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ConsumeRetainerCommand { ProjectId = id, UpToDate = reader.ReadDateOnly(body ?? default, "up_to_date") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a revenue recognition run.</summary>
    /// <param name="id">The project.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateRevenueRecognitionCommand> RecognitionAsync(Guid id, JsonElement body, IValidator<CreateRevenueRecognitionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateRevenueRecognitionCommand
        {
            ProjectId = id,
            AccountingPeriodDate = reader.ReadDateOnly(body, "accounting_period_date"),
            OverrideCompletionPercentage = reader.ReadDecimal(body, "override_completion_percentage"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a valuation of the work in progress of the open projects, or of one named in the body.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RunWipRecognitionCommand> WipAsync(JsonElement body, IValidator<RunWipRecognitionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var project = reader.ReadGuid(body, "project_id");
        var command = new RunWipRecognitionCommand
        {
            ProjectId = project.Value,
            ProjectInBody = project.Value is not null,
            PeriodEndDate = reader.ReadDateOnly(body, "period_end_date"),
            ValuationMethod = reader.ReadString(body, "valuation_method"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a valuation of the work in progress of a project.</summary>
    /// <param name="id">The project.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RunWipRecognitionCommand> WipProjectAsync(Guid id, JsonElement body, IValidator<RunWipRecognitionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RunWipRecognitionCommand
        {
            ProjectId = id,
            PeriodEndDate = reader.ReadDateOnly(body, "period_end_date"),
            ValuationMethod = reader.ReadString(body, "valuation_method"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the closure of a project.</summary>
    /// <param name="id">The project.</param>
    /// <param name="body">The optional body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CloseProjectCommand> CloseAsync(Guid id, JsonElement? body, IValidator<CloseProjectCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CloseProjectCommand { ProjectId = id, Reason = reader.ReadString(body ?? default, "reason") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
