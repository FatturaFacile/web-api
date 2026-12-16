// <copyright file="UpdateDunningStrategyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.CreditManagement.Dunning;

/// <summary>Validates <see cref="UpdateDunningStrategyCommand"/>.</summary>
public sealed class UpdateDunningStrategyCommandValidator : AbstractValidator<UpdateDunningStrategyCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateDunningStrategyCommandValidator"/> class.</summary>
    public UpdateDunningStrategyCommandValidator()
    {
        this.Check((command, failures) => DunningStrategyRules.Check(failures, command, Presence.RequiredWhenSent));
    }
}
