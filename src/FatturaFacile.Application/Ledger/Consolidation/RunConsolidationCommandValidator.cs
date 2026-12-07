// <copyright file="RunConsolidationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Validates <see cref="RunConsolidationCommand"/> (Laravel "RunConsolidationRequest"): the fiscal period is required and belongs to the
/// tenant. A group that does not exist passes so that the handler answers 404 for it.
/// </summary>
public sealed class RunConsolidationCommandValidator : AbstractValidator<RunConsolidationCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RunConsolidationCommandValidator"/> class.
    /// </summary>
    /// <param name="periods">The consolidation period check.</param>
    public RunConsolidationCommandValidator(ConsolidationPeriodCheck periods)
    {
        ArgumentNullException.ThrowIfNull(periods);
        _ = RuleFor(c => c.FiscalPeriodId)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The fiscal period id field is required.")
            .MustAsync((command, id, cancellationToken) => periods.ExistsOrGroupMissingAsync(command.GroupId, id, cancellationToken))
            .WithMessage(ConsolidationErrors.PeriodInvalidMessage)
            .OverridePropertyName("fiscal_period_id");
    }
}
