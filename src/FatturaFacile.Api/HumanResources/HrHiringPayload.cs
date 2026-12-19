// <copyright file="HrHiringPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.HumanResources.Recruiting;
using FluentValidation;

namespace FatturaFacile.Api.HumanResources;

/// <summary>Reads the request bodies of the job postings, the job applications and the recruiting settings.</summary>
public static class HrHiringPayload
{
    /// <summary>Reads the body of <see cref="CreateJobPostingCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateJobPostingCommand> PostingAsync(JsonElement body, IValidator<CreateJobPostingCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateJobPostingCommand
        {
            Title = reader.ReadString(body, "title"),
            Description = reader.ReadString(body, "description"),
            DepartmentId = reader.ReadGuid(body, "department_id"),
            PositionId = reader.ReadGuid(body, "position_id"),
            Location = reader.ReadString(body, "location"),
            EmploymentType = reader.ReadString(body, "employment_type"),
            Status = reader.ReadString(body, "status"),
            OpensOn = reader.ReadDateOnly(body, "opens_on"),
            ClosesOn = reader.ReadDateOnly(body, "closes_on"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveRecruitingSettingsCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveRecruitingSettingsCommand> SettingsAsync(JsonElement body, IValidator<SaveRecruitingSettingsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveRecruitingSettingsCommand { RetentionDays = reader.ReadInt(body, "retention_days") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CreateJobApplicationCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateJobApplicationCommand> ApplicationAsync(JsonElement body, IValidator<CreateJobApplicationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateJobApplicationCommand
        {
            JobPostingId = reader.ReadGuid(body, "job_posting_id"),
            FirstName = reader.ReadString(body, "first_name"),
            LastName = reader.ReadString(body, "last_name"),
            Email = reader.ReadString(body, "email"),
            Phone = reader.ReadString(body, "phone"),
            CoverNote = reader.ReadString(body, "cover_note"),
            Source = reader.ReadString(body, "source"),
            ConsentUntil = reader.ReadDateOnly(body, "consent_until"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="MoveJobApplicationCommand"/>.</summary>
    /// <param name="id">The application, from the route.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<MoveJobApplicationCommand> MoveAsync(Guid id, JsonElement body, IValidator<MoveJobApplicationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new MoveJobApplicationCommand { Id = id, PipelineStageId = reader.ReadGuid(body, "pipeline_stage_id") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="AddInterviewNoteCommand"/>.</summary>
    /// <param name="id">The application, from the route.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AddInterviewNoteCommand> NoteAsync(Guid id, JsonElement body, IValidator<AddInterviewNoteCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AddInterviewNoteCommand
        {
            Id = id,
            InterviewedAt = reader.ReadDate(body, "interviewed_at"),
            Rating = reader.ReadInt(body, "rating"),
            Note = reader.ReadString(body, "note"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="RecordApplicationConsentCommand"/>.</summary>
    /// <param name="id">The application, from the route.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordApplicationConsentCommand> ConsentAsync(Guid id, JsonElement body, IValidator<RecordApplicationConsentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordApplicationConsentCommand { Id = id, ConsentUntil = reader.ReadDateOnly(body, "consent_until") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="HireJobApplicationCommand"/>.</summary>
    /// <param name="id">The application, from the route.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<HireJobApplicationCommand> HireAsync(Guid id, JsonElement body, IValidator<HireJobApplicationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new HireJobApplicationCommand
        {
            Id = id,
            BaseAnnualSalary = reader.ReadDecimal(body, "base_annual_salary"),
            HireDate = reader.ReadDateOnly(body, "hire_date"),
            WorkEmail = reader.ReadString(body, "work_email"),
            DepartmentId = reader.ReadGuid(body, "department_id"),
            PositionId = reader.ReadGuid(body, "position_id"),
            EmploymentType = reader.ReadString(body, "employment_type"),
            ContractType = reader.ReadString(body, "contract_type"),
            WeeklyHours = reader.ReadDecimal(body, "weekly_hours"),
            ProbationMonths = reader.ReadInt(body, "probation_months"),
            OnboardingTemplateId = reader.ReadGuid(body, "onboarding_template_id"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
