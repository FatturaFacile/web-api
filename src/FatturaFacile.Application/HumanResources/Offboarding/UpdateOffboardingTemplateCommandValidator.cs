// <copyright file="UpdateOffboardingTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>Validates <see cref="UpdateOffboardingTemplateCommand"/>.</summary>
public sealed class UpdateOffboardingTemplateCommandValidator : AbstractValidator<UpdateOffboardingTemplateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateOffboardingTemplateCommandValidator"/> class.</summary>
    public UpdateOffboardingTemplateCommandValidator()
    {
        this.Check<UpdateOffboardingTemplateCommand>((command, failures) => OffboardingValidation.Check(failures, command, Presence.RequiredWhenSent));
    }
}
