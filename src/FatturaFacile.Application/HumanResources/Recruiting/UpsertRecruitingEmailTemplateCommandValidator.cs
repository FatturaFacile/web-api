// <copyright file="UpsertRecruitingEmailTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Validates <see cref="UpsertRecruitingEmailTemplateCommand"/>.</summary>
public sealed class UpsertRecruitingEmailTemplateCommandValidator : AbstractValidator<UpsertRecruitingEmailTemplateCommand>
{
    /// <summary>The longest subject.</summary>
    public const int MaximumSubject = 255;

    /// <summary>The longest body.</summary>
    public const int MaximumBody = 20_000;

    /// <summary>Initializes a new instance of the <see cref="UpsertRecruitingEmailTemplateCommandValidator"/> class.</summary>
    public UpsertRecruitingEmailTemplateCommandValidator()
    {
        this.Check<UpsertRecruitingEmailTemplateCommand>((command, failures) =>
        {
            ContractRules.Text(failures, "subject", command.Subject, Presence.Required, MaximumSubject);
            ContractRules.Text(failures, "body", command.Body, Presence.Required, MaximumBody);
            _ = ContractRules.Filled(failures, "is_enabled", command.IsEnabled, Presence.Required);
        });
    }
}
