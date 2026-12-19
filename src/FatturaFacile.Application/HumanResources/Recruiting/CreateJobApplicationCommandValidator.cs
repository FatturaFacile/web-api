// <copyright file="CreateJobApplicationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Validates <see cref="CreateJobApplicationCommand"/>.</summary>
public sealed class CreateJobApplicationCommandValidator : AbstractValidator<CreateJobApplicationCommand>
{
    /// <summary>The longest cover note.</summary>
    public const int MaximumCoverNote = 20_000;

    /// <summary>Initializes a new instance of the <see cref="CreateJobApplicationCommandValidator"/> class.</summary>
    /// <param name="postings">The postings.</param>
    /// <param name="clock">The clock.</param>
    public CreateJobApplicationCommandValidator(IRepository<JobPosting> postings, TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(postings);
        ArgumentNullException.ThrowIfNull(clock);
        this.Check<CreateJobApplicationCommand>((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "job_posting_id", command.JobPostingId, Presence.Required);
            ContractRules.Text(failures, "first_name", command.FirstName, Presence.Required, 100);
            ContractRules.Text(failures, "last_name", command.LastName, Presence.Required, 100);
            ContractRules.Text(failures, "email", command.Email, Presence.Required, 180);
            if (command.Email.Or(fallback: null) is { } email && !RecruitingEmail.IsValid(email))
            {
                ContractRules.Add(failures, "email", "The email field must be a valid email address.");
            }

            ContractRules.Text(failures, "phone", command.Phone, Presence.Optional, 50);
            ContractRules.Text(failures, "cover_note", command.CoverNote, Presence.Optional, MaximumCoverNote);
            ContractRules.Text(failures, "source", command.Source, Presence.Optional, 60);
            if (command.ConsentUntil.Or(fallback: null) is { } consent && consent <= DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime))
            {
                ContractRules.Add(failures, "consent_until", "The consent until field must be a date after today.");
            }
        });
        this.CheckLookups<CreateJobApplicationCommand>(async (command, failures, cancellationToken) =>
        {
            if (command.JobPostingId.Or(fallback: null) is { } id && !await postings.AnyAsync(x => x.Id == id, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "job_posting_id", "The selected job posting id is invalid.");
            }
        });
    }
}
