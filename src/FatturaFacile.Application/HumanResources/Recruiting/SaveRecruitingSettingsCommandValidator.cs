// <copyright file="SaveRecruitingSettingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.TimeRules;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Validates <see cref="SaveRecruitingSettingsCommand"/>.</summary>
public sealed class SaveRecruitingSettingsCommandValidator : AbstractValidator<SaveRecruitingSettingsCommand>
{
    /// <summary>The most days an ended application can be kept.</summary>
    public const int MaximumRetentionDays = 3650;

    /// <summary>Initializes a new instance of the <see cref="SaveRecruitingSettingsCommandValidator"/> class.</summary>
    public SaveRecruitingSettingsCommandValidator()
    {
        this.Check<SaveRecruitingSettingsCommand>((command, failures) =>
            TimeRulesValidation.Whole(failures, "retention_days", command.RetentionDays, Presence.Required, 1, MaximumRetentionDays));
    }
}
