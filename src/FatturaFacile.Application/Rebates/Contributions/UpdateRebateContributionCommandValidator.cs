// <copyright file="UpdateRebateContributionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Rebates.Contributions;

/// <summary>
/// Validates <see cref="UpdateRebateContributionCommand"/>, worded like the Laravel "ContributionRequest" of a PUT.
/// </summary>
public sealed class UpdateRebateContributionCommandValidator : AbstractValidator<UpdateRebateContributionCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateRebateContributionCommandValidator"/> class.
    /// </summary>
    public UpdateRebateContributionCommandValidator()
    {
        this.Check((command, failures) => RebateContributionRules.Check(failures, command.Kind, command.Description, command.Amount, command.DueOn, creating: false));
    }
}
