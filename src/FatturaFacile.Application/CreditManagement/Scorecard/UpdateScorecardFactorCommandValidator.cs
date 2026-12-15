// <copyright file="UpdateScorecardFactorCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.CreditManagement.Scorecard;

/// <summary>Validates <see cref="UpdateScorecardFactorCommand"/>.</summary>
public sealed class UpdateScorecardFactorCommandValidator : AbstractValidator<UpdateScorecardFactorCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateScorecardFactorCommandValidator"/> class.</summary>
    public UpdateScorecardFactorCommandValidator()
    {
        this.Check((command, failures) => ScorecardFactorRules.Check(failures, command, Presence.RequiredWhenSent));
    }
}
