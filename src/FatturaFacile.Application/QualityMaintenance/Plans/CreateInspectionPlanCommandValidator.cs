// <copyright file="CreateInspectionPlanCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.QualityMaintenance.Plans;

/// <summary>Validates <see cref="CreateInspectionPlanCommand"/>.</summary>
public sealed class CreateInspectionPlanCommandValidator : AbstractValidator<CreateInspectionPlanCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateInspectionPlanCommandValidator"/> class.</summary>
    /// <param name="rules">The plan rules.</param>
    public CreateInspectionPlanCommandValidator(InspectionPlanRules rules)
    {
        this.Check((command, failures) =>
        {
            InspectionPlanRules.CheckCode(failures, command.Code);
            InspectionPlanRules.Check(failures, command, creating: true);
        });
        this.CheckLookups((command, failures, cancellationToken) => rules.CheckReferencesAsync(failures, command, cancellationToken));
    }
}
