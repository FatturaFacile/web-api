// <copyright file="ReviseInspectionPlanCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.QualityMaintenance.Plans;

/// <summary>Validates <see cref="ReviseInspectionPlanCommand"/>.</summary>
public sealed class ReviseInspectionPlanCommandValidator : AbstractValidator<ReviseInspectionPlanCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ReviseInspectionPlanCommandValidator"/> class.</summary>
    /// <param name="rules">The plan rules.</param>
    public ReviseInspectionPlanCommandValidator(InspectionPlanRules rules)
    {
        this.Check((command, failures) => InspectionPlanRules.Check(failures, command, creating: false));
        this.CheckLookups((command, failures, cancellationToken) => rules.CheckReferencesAsync(failures, command, cancellationToken));
    }
}
