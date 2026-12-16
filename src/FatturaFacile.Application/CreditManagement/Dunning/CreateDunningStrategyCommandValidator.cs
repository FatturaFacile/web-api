// <copyright file="CreateDunningStrategyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.CreditManagement.Dunning;

/// <summary>Validates <see cref="CreateDunningStrategyCommand"/>.</summary>
public sealed class CreateDunningStrategyCommandValidator : AbstractValidator<CreateDunningStrategyCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateDunningStrategyCommandValidator"/> class.</summary>
    public CreateDunningStrategyCommandValidator()
    {
        this.Check((command, failures) => DunningStrategyRules.Check(failures, command, Presence.Required));
    }
}
