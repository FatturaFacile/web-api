// <copyright file="RunClosingStageCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Ledger.Closing;

/// <summary>
/// Validates <see cref="RunClosingStageCommand"/> (Laravel "ClosingWorkflowRequest"): the ledger book, when given, is one of the
/// accepted books.
/// </summary>
public sealed class RunClosingStageCommandValidator : AbstractValidator<RunClosingStageCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RunClosingStageCommandValidator"/> class.
    /// </summary>
    public RunClosingStageCommandValidator()
    {
        _ = RuleFor(c => c.Ledger)
            .Must(ClosingLedgerBooks.IsAccepted)
            .WithMessage("The selected ledger is invalid.")
            .OverridePropertyName("ledger");
    }
}
