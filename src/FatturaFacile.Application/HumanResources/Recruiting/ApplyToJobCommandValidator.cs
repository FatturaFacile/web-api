// <copyright file="ApplyToJobCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Validates <see cref="ApplyToJobCommand"/>, worded like the Laravel form request.</summary>
public sealed class ApplyToJobCommandValidator : AbstractValidator<ApplyToJobCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ApplyToJobCommandValidator"/> class.</summary>
    public ApplyToJobCommandValidator()
    {
        this.Check<ApplyToJobCommand>((command, failures) =>
        {
            ContractRules.Text(failures, "first_name", command.FirstName, Presence.Required, 100);
            ContractRules.Text(failures, "last_name", command.LastName, Presence.Required, 100);
            ContractRules.Text(failures, "email", command.Email, Presence.Required, 180);
            if (command.Email.Or(fallback: null) is { Length: > 0 } email && !email.Contains('@', StringComparison.Ordinal))
            {
                ContractRules.Add(failures, "email", "The email field must be a valid email address.");
            }

            ContractRules.Text(failures, "phone", command.Phone, Presence.Optional, 50);
            ContractRules.Text(failures, "cover_letter", command.CoverLetter, Presence.Optional, 20_000);
            ContractRules.OneOf(failures, "locale", command.Locale, Presence.Required, RecruitingLocales.All);
            if (command.ConsentAccepted.Or(fallback: null) != true)
            {
                ContractRules.Add(failures, "consent_accepted", command.ConsentAccepted.HasValue && command.ConsentAccepted.Value is not null ? "The consent accepted field must be accepted." : "The consent accepted field is required.");
            }

            ContractRules.Text(failures, "consent_text_version", command.ConsentTextVersion, Presence.Required, 60);
            if (!string.IsNullOrEmpty(command.Website.Or(fallback: null)))
            {
                ContractRules.Add(failures, "website", "The website field is prohibited.");
            }

            Cv(failures, command);
        });
    }

    private static void Cv(ICollection<FluentValidation.Results.ValidationFailure> failures, ApplyToJobCommand command)
    {
        if (command.Cv is not { } cv)
        {
            ContractRules.Add(failures, "cv", "The cv field is required.");
        }
        else if (cv.Content.Length > CandidateCvRules.MaximumKilobytes * 1024L)
        {
            ContractRules.Add(failures, "cv", $"The cv field must not be greater than {CandidateCvRules.MaximumKilobytes.ToString(CultureInfo.InvariantCulture)} kilobytes.");
        }
        else if (CandidateCvRules.ContentTypeOf(cv) is null)
        {
            ContractRules.Add(failures, "cv", "The cv field must be a file of type: pdf, doc, docx.");
        }
    }
}
