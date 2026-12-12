// <copyright file="RebateSettlementStepValidatorRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.Rebates.Proposals;

/// <summary>
/// The field rules shared by the steps of a settlement proposal, worded like the Laravel "SettlementTransitionRequest".
/// </summary>
public static class RebateSettlementStepValidatorRules
{
    /// <summary>Checks the version of a step: when sent, a whole number of at least 1.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="step">The step.</param>
    public static void Check(ICollection<ValidationFailure> failures, IRebateSettlementStep step)
    {
        ArgumentNullException.ThrowIfNull(step);
        ContractRules.WholeNumber(failures, "version", step.Version, Presence.Optional, 1);
    }
}
