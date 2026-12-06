// <copyright file="GetClosingWorkflowQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Ledger.Closing;

/// <summary>
/// Validates <see cref="GetClosingWorkflowQuery"/> (Laravel "ClosingWorkflowRequest"): the ledger book, when given, is one of the
/// accepted books.
/// </summary>
public sealed class GetClosingWorkflowQueryValidator : AbstractValidator<GetClosingWorkflowQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetClosingWorkflowQueryValidator"/> class.
    /// </summary>
    public GetClosingWorkflowQueryValidator()
    {
        _ = RuleFor(q => q.Ledger)
            .Must(ClosingLedgerBooks.IsAccepted)
            .WithMessage("The selected ledger is invalid.")
            .OverridePropertyName("ledger");
    }
}
