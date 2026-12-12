// <copyright file="SubmitRebateSettlementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Rebates.Proposals;

/// <summary>
/// Validates <see cref="SubmitRebateSettlementCommand"/>: the version, when sent.
/// </summary>
public sealed class SubmitRebateSettlementCommandValidator : AbstractValidator<SubmitRebateSettlementCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SubmitRebateSettlementCommandValidator"/> class.
    /// </summary>
    public SubmitRebateSettlementCommandValidator()
    {
        this.Check((command, failures) => RebateSettlementStepValidatorRules.Check(failures, command));
    }
}
