// <copyright file="CreateOffboardingTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>Validates <see cref="CreateOffboardingTemplateCommand"/>.</summary>
public sealed class CreateOffboardingTemplateCommandValidator : AbstractValidator<CreateOffboardingTemplateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateOffboardingTemplateCommandValidator"/> class.</summary>
    public CreateOffboardingTemplateCommandValidator()
    {
        this.Check<CreateOffboardingTemplateCommand>((command, failures) => OffboardingValidation.Check(failures, command, Presence.Required));
    }
}
