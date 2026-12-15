// <copyright file="CreateScorecardFactorCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.CreditManagement.Scorecard;

/// <summary>Validates <see cref="CreateScorecardFactorCommand"/>.</summary>
public sealed class CreateScorecardFactorCommandValidator : AbstractValidator<CreateScorecardFactorCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateScorecardFactorCommandValidator"/> class.</summary>
    public CreateScorecardFactorCommandValidator()
    {
        this.Check((command, failures) => ScorecardFactorRules.Check(failures, command, Presence.Required));
    }
}
