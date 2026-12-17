// <copyright file="UpdateInspectionPlanCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.QualityMaintenance.Plans;

/// <summary>Validates <see cref="UpdateInspectionPlanCommand"/>.</summary>
public sealed class UpdateInspectionPlanCommandValidator : AbstractValidator<UpdateInspectionPlanCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateInspectionPlanCommandValidator"/> class.</summary>
    /// <param name="rules">The plan rules.</param>
    public UpdateInspectionPlanCommandValidator(InspectionPlanRules rules)
    {
        this.Check((command, failures) => InspectionPlanRules.Check(failures, command, creating: false));
        this.CheckLookups((command, failures, cancellationToken) => rules.CheckReferencesAsync(failures, command, cancellationToken));
    }
}
