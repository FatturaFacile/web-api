// <copyright file="CreateRateCardCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Validates <see cref="CreateRateCardCommand"/>.</summary>
public sealed class CreateRateCardCommandValidator : AbstractValidator<CreateRateCardCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateRateCardCommandValidator"/> class.</summary>
    public CreateRateCardCommandValidator()
    {
        this.Check((command, failures) => TimeEntryRules.RateCard(failures, command));
    }
}
