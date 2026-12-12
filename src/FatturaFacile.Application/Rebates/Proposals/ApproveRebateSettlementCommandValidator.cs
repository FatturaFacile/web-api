// <copyright file="ApproveRebateSettlementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Rebates.Proposals;

/// <summary>
/// Validates <see cref="ApproveRebateSettlementCommand"/>: the version, when sent.
/// </summary>
public sealed class ApproveRebateSettlementCommandValidator : AbstractValidator<ApproveRebateSettlementCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ApproveRebateSettlementCommandValidator"/> class.
    /// </summary>
    public ApproveRebateSettlementCommandValidator()
    {
        this.Check((command, failures) => RebateSettlementStepValidatorRules.Check(failures, command));
    }
}
