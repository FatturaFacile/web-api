// <copyright file="RunReconciliationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Reconciliations;

/// <summary>
/// Validates <see cref="RunReconciliationCommand"/>.
/// </summary>
public sealed class RunReconciliationCommandValidator : AbstractValidator<RunReconciliationCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RunReconciliationCommandValidator"/> class.
    /// </summary>
    public RunReconciliationCommandValidator()
    {
        _ = RuleFor(c => c.ReconciliationType)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The reconciliation type field is required.")
            .Must(ReconciliationTypes.IsValid)
            .WithMessage("The selected reconciliation type is invalid.")
            .OverridePropertyName("reconciliation_type");
        _ = RuleFor(c => c.FiscalPeriodId)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The fiscal period id field is required.")
            .Must(id => Guid.TryParseExact(id, "D", out _))
            .WithMessage("The fiscal period id field must be a valid UUID.")
            .OverridePropertyName("fiscal_period_id");
    }
}
