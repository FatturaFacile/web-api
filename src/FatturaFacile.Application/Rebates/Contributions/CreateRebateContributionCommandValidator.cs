// <copyright file="CreateRebateContributionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Rebates.Contributions;

/// <summary>
/// Validates <see cref="CreateRebateContributionCommand"/>, worded like the Laravel "ContributionRequest".
/// </summary>
public sealed class CreateRebateContributionCommandValidator : AbstractValidator<CreateRebateContributionCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateRebateContributionCommandValidator"/> class.
    /// </summary>
    public CreateRebateContributionCommandValidator()
    {
        this.Check((command, failures) => RebateContributionRules.Check(failures, command.Kind, command.Description, command.Amount, command.DueOn, creating: true));
    }
}
