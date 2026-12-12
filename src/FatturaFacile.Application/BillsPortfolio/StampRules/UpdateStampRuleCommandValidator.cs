// <copyright file="UpdateStampRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.BillsPortfolio.StampRules;

/// <summary>The rules of <see cref="UpdateStampRuleCommand"/>.</summary>
public sealed class UpdateStampRuleCommandValidator : AbstractValidator<UpdateStampRuleCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateStampRuleCommandValidator"/> class.
    /// </summary>
    public UpdateStampRuleCommandValidator()
    {
        this.Check((command, failures) => StampRuleRules.Check(failures, command, Presence.RequiredWhenSent));
    }
}
