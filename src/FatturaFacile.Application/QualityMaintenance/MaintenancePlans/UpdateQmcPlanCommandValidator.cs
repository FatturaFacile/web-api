// <copyright file="UpdateQmcPlanCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.QualityMaintenance.MaintenancePlans;

/// <summary>Validates <see cref="UpdateQmcPlanCommand"/>.</summary>
public sealed class UpdateQmcPlanCommandValidator : AbstractValidator<UpdateQmcPlanCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateQmcPlanCommandValidator"/> class.</summary>
    public UpdateQmcPlanCommandValidator()
    {
        this.Check((command, failures) => QmcPlanRules.Check(failures, command, creating: false));
    }
}
