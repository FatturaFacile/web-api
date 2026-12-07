// <copyright file="GetIntercompanyReconciliationQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Validates <see cref="GetIntercompanyReconciliationQuery"/> (Laravel "RunConsolidationRequest"): the fiscal period is required and
/// belongs to the tenant. A group that does not exist passes so that the handler answers 404 for it.
/// </summary>
public sealed class GetIntercompanyReconciliationQueryValidator : AbstractValidator<GetIntercompanyReconciliationQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetIntercompanyReconciliationQueryValidator"/> class.
    /// </summary>
    /// <param name="periods">The consolidation period check.</param>
    public GetIntercompanyReconciliationQueryValidator(ConsolidationPeriodCheck periods)
    {
        ArgumentNullException.ThrowIfNull(periods);
        _ = RuleFor(q => q.FiscalPeriodId)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The fiscal period id field is required.")
            .MustAsync((query, id, cancellationToken) => periods.ExistsOrGroupMissingAsync(query.GroupId, id, cancellationToken))
            .WithMessage(ConsolidationErrors.PeriodInvalidMessage)
            .OverridePropertyName("fiscal_period_id");
    }
}
