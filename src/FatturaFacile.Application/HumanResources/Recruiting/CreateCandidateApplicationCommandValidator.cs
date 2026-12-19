// <copyright file="CreateCandidateApplicationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Validates <see cref="CreateCandidateApplicationCommand"/>.</summary>
public sealed class CreateCandidateApplicationCommandValidator : AbstractValidator<CreateCandidateApplicationCommand>
{
    private static readonly string[] Sources = [ApplicationSources.CareersPage, ApplicationSources.Manual, ApplicationSources.Referral, ApplicationSources.JobBoard];

    /// <summary>Initializes a new instance of the <see cref="CreateCandidateApplicationCommandValidator"/> class.</summary>
    /// <param name="openings">The job openings.</param>
    public CreateCandidateApplicationCommandValidator(IRepository<JobOpening> openings)
    {
        ArgumentNullException.ThrowIfNull(openings);
        this.Check<CreateCandidateApplicationCommand>((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "job_opening_id", command.JobOpeningId, Presence.Required);
            ContractRules.Text(failures, "first_name", command.FirstName, Presence.Required, 100);
            ContractRules.Text(failures, "last_name", command.LastName, Presence.Required, 100);
            ContractRules.Text(failures, "email", command.Email, Presence.Required, 180);
            if (command.Email.Or(fallback: null) is { Length: > 0 } email && !RecruitingEmail.IsValid(email.Trim()))
            {
                ContractRules.Add(failures, "email", "The email field must be a valid email address.");
            }

            ContractRules.Text(failures, "phone", command.Phone, Presence.Optional, 50);
            ContractRules.Text(failures, "cover_letter", command.CoverLetter, Presence.Optional, 20_000);
            ContractRules.OneOf(failures, "locale", command.Locale, Presence.Optional, RecruitingLocales.All);
            ContractRules.OneOf(failures, "source", command.Source, Presence.Optional, Sources);
            if (command.RetentionMonths.Or(fallback: null) is { } months && !UpdateRecruitingConfigurationCommandValidator.AllowedRetentionMonths.Contains(months))
            {
                ContractRules.Add(failures, "retention_months", "The selected retention months is invalid.");
            }

            Cv(failures, command);
        });
        this.CheckLookups<CreateCandidateApplicationCommand>(async (command, failures, cancellationToken) =>
        {
            if (command.JobOpeningId.Or(fallback: null) is { } id && !await openings.AnyAsync(x => x.Id == id, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "job_opening_id", "The selected job opening id is invalid.");
            }
        });
    }

    private static void Cv(ICollection<FluentValidation.Results.ValidationFailure> failures, CreateCandidateApplicationCommand command)
    {
        if (command.Cv is not { } cv)
        {
            return;
        }

        if (cv.Content.Length > CandidateCvRules.MaximumKilobytes * 1024L)
        {
            ContractRules.Add(failures, "cv", $"The cv field must not be greater than {CandidateCvRules.MaximumKilobytes.ToString(CultureInfo.InvariantCulture)} kilobytes.");
        }
        else if (CandidateCvRules.ContentTypeOf(cv) is null)
        {
            ContractRules.Add(failures, "cv", "The cv field must be a file of type: pdf, doc, docx.");
        }
    }
}
