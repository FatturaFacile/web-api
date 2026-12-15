// <copyright file="RunSmartReconciliationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>Validates a run.</summary>
public sealed class RunSmartReconciliationCommandValidator : AbstractValidator<RunSmartReconciliationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RunSmartReconciliationCommandValidator"/> class.</summary>
    public RunSmartReconciliationCommandValidator()
    {
        _ = RuleFor(c => c.StatementId).NotEmpty().WithMessage("The statement id field is required.").OverridePropertyName("statement_id");
    }
}
