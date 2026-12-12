// <copyright file="CancelRebateSettlementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Rebates.Proposals;

/// <summary>
/// Validates <see cref="CancelRebateSettlementCommand"/>: the version, when sent.
/// </summary>
public sealed class CancelRebateSettlementCommandValidator : AbstractValidator<CancelRebateSettlementCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CancelRebateSettlementCommandValidator"/> class.
    /// </summary>
    public CancelRebateSettlementCommandValidator()
    {
        this.Check((command, failures) => RebateSettlementStepValidatorRules.Check(failures, command));
    }
}
