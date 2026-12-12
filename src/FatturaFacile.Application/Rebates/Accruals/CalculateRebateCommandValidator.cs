// <copyright file="CalculateRebateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Rebates.Accruals;

/// <summary>
/// Validates <see cref="CalculateRebateCommand"/>: the date is optional.
/// </summary>
public sealed class CalculateRebateCommandValidator : AbstractValidator<CalculateRebateCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CalculateRebateCommandValidator"/> class.
    /// </summary>
    public CalculateRebateCommandValidator()
    {
        this.Check((command, failures) => _ = ContractRules.Filled(failures, "as_of", command.AsOf, Presence.Optional));
    }
}
