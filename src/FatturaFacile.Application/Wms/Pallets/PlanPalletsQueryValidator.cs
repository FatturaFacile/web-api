// <copyright file="PlanPalletsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.Pallets;

/// <summary>
/// Validates a plan request.
/// </summary>
public sealed class PlanPalletsQueryValidator : AbstractValidator<PlanPalletsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PlanPalletsQueryValidator"/> class.
    /// </summary>
    /// <param name="rules">The criteria rules.</param>
    public PlanPalletsQueryValidator(PalletCriteriaRules rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        this.Check((query, failures) => PalletCriteriaRules.Check(failures, query.Criteria));
        this.CheckLookups((query, failures, cancellationToken) => rules.CheckReferencesAsync(failures, query.Criteria, cancellationToken));
    }
}
