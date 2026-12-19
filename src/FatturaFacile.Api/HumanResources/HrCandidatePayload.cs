// <copyright file="HrCandidatePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.HumanResources.Recruiting;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.HumanResources;

/// <summary>Reads the request bodies of the candidate applications, their scorecards and offers into commands.</summary>
public static class HrCandidatePayload
{
    /// <summary>Reads the multipart form of <see cref="CreateCandidateApplicationCommand"/>.</summary>
    /// <param name="cv">The uploaded CV, or null.</param>
    /// <param name="form">The form fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateCandidateApplicationCommand> CreateAsync(IFormFile? cv, IFormCollection form, IValidator<CreateCandidateApplicationCommand> validator, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(form);
        return CreateCoreAsync(cv, form, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="UpdateCandidateApplicationCommand"/>.</summary>
    /// <param name="id">The application.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateCandidateApplicationCommand> UpdateAsync(Guid id, JsonElement body, IValidator<UpdateCandidateApplicationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new UpdateCandidateApplicationCommand(id, reader.ReadString(body, "notes"), reader.ReadString(body, "phone")), validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="MoveCandidateApplicationCommand"/>.</summary>
    /// <param name="id">The application.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<MoveCandidateApplicationCommand> MoveAsync(Guid id, JsonElement body, IValidator<MoveCandidateApplicationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new MoveCandidateApplicationCommand
        {
            Id = id,
            Stage = reader.ReadString(body, "stage"),
            BoardPosition = reader.ReadInt(body, "board_position"),
            RejectionReasonCode = reader.ReadString(body, "rejection_reason_code"),
            RejectionNote = reader.ReadString(body, "rejection_note"),
            SendEmail = reader.ReadBoolean(body, "send_email"),
            Note = reader.ReadString(body, "note"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="ExtendCandidateConsentCommand"/>.</summary>
    /// <param name="id">The application.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ExtendCandidateConsentCommand> ConsentAsync(Guid id, JsonElement body, IValidator<ExtendCandidateConsentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new ExtendCandidateConsentCommand(id, reader.ReadInt(body, "months")), validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="HireCandidateApplicationCommand"/>.</summary>
    /// <param name="id">The application.</param>
    /// <param name="body">The request body, which may be empty.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<HireCandidateApplicationCommand> HireAsync(Guid id, JsonElement body, IValidator<HireCandidateApplicationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new HireCandidateApplicationCommand
        {
            Id = id,
            HireDate = reader.ReadDateOnly(body, "hire_date"),
            WorkEmail = reader.ReadString(body, "work_email"),
            ManagerId = reader.ReadGuid(body, "manager_id"),
            StartOnboarding = reader.ReadBoolean(body, "start_onboarding"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SubmitInterviewScorecardCommand"/>.</summary>
    /// <param name="id">The application.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SubmitInterviewScorecardCommand> ScorecardAsync(Guid id, JsonElement body, IValidator<SubmitInterviewScorecardCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SubmitInterviewScorecardCommand
        {
            ApplicationId = id,
            Stage = reader.ReadString(body, "stage"),
            CriteriaScores = Criteria(reader, body),
            Recommendation = reader.ReadString(body, "recommendation"),
            Notes = reader.ReadString(body, "notes"),
            InterviewedAt = reader.ReadDate(body, "interviewed_at"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CreateCandidateOfferCommand"/>.</summary>
    /// <param name="id">The application.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateCandidateOfferCommand> OfferAsync(Guid id, JsonElement body, IValidator<CreateCandidateOfferCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateCandidateOfferCommand
        {
            ApplicationId = id,
            ProposedSalary = reader.ReadDecimal(body, "proposed_salary"),
            Currency = reader.ReadString(body, "currency"),
            StartDate = reader.ReadDateOnly(body, "start_date"),
            EmploymentType = reader.ReadString(body, "employment_type"),
            ContractType = reader.ReadString(body, "contract_type"),
            WeeklyHours = reader.ReadDecimal(body, "weekly_hours"),
            ProbationMonths = reader.ReadInt(body, "probation_months"),
            ValidUntil = reader.ReadDateOnly(body, "valid_until"),
            Send = reader.ReadBoolean(body, "send"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="DeclineJobOfferCommand"/>.</summary>
    /// <param name="id">The offer.</param>
    /// <param name="body">The request body, which may be empty.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<DeclineJobOfferCommand> DeclineAsync(Guid id, JsonElement body, IValidator<DeclineJobOfferCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new DeclineJobOfferCommand(id, reader.ReadString(body, "note")), validator, cancellationToken);
    }

    private static async Task<CreateCandidateApplicationCommand> CreateCoreAsync(IFormFile? cv, IFormCollection form, IValidator<CreateCandidateApplicationCommand> validator, CancellationToken cancellationToken)
    {
        var body = JsonSerializer.SerializeToElement(form.ToDictionary(x => x.Key, x => x.Value.ToString(), StringComparer.Ordinal));
        var reader = new JsonFieldReader();
        var command = new CreateCandidateApplicationCommand
        {
            JobOpeningId = reader.ReadGuid(body, "job_opening_id"),
            FirstName = reader.ReadString(body, "first_name"),
            LastName = reader.ReadString(body, "last_name"),
            Email = reader.ReadString(body, "email"),
            Phone = reader.ReadString(body, "phone"),
            CoverLetter = reader.ReadString(body, "cover_letter"),
            Locale = reader.ReadString(body, "locale"),
            Source = reader.ReadString(body, "source"),
            RetentionMonths = reader.ReadInt(body, "retention_months"),
            Cv = await HrCareersPayload.ReadCvAsync(cv, cancellationToken).ConfigureAwait(false),
        };
        return await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false);
    }

    private static Optional<IReadOnlyList<ScorecardCriterionInput>?> Criteria(JsonFieldReader reader, JsonElement body)
    {
        var list = reader.ReadArray(body, "criteria_scores");
        if (!list.HasValue || list.Value is not { } items)
        {
            return default;
        }

        var criteria = new List<ScorecardCriterionInput>();
        for (var index = 0; index < items.Count; index++)
        {
            var prefix = $"criteria_scores.{index.ToString(CultureInfo.InvariantCulture)}";
            criteria.Add(new ScorecardCriterionInput
            {
                Criterion = reader.ReadString(items[index], "criterion", $"{prefix}.criterion"),
                Score = reader.ReadInt(items[index], "score", $"{prefix}.score"),
                Comment = reader.ReadString(items[index], "comment", $"{prefix}.comment"),
            });
        }

        return new Optional<IReadOnlyList<ScorecardCriterionInput>?>(criteria);
    }
}
