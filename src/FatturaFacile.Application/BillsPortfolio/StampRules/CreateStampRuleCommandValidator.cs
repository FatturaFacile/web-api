// <copyright file="CreateStampRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.BillsPortfolio.StampRules;

/// <summary>The rules of <see cref="CreateStampRuleCommand"/>.</summary>
public sealed class CreateStampRuleCommandValidator : AbstractValidator<CreateStampRuleCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateStampRuleCommandValidator"/> class.
    /// </summary>
    public CreateStampRuleCommandValidator()
    {
        this.Check((command, failures) => StampRuleRules.Check(failures, command, Presence.Required));
    }
}
