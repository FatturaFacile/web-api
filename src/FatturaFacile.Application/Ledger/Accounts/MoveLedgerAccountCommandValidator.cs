// <copyright file="MoveLedgerAccountCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Accounts;

/// <summary>
/// Validates <see cref="MoveLedgerAccountCommand"/> with the rules of Laravel "MoveChartOfAccountRequest".
/// </summary>
public sealed class MoveLedgerAccountCommandValidator : AbstractValidator<MoveLedgerAccountCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MoveLedgerAccountCommandValidator"/> class.
    /// </summary>
    /// <param name="accounts">The account repository.</param>
    public MoveLedgerAccountCommandValidator(IRepository<LedgerAccount> accounts)
    {
        _ = When(c => c.ParentAccountId is not null, () =>
            RuleFor(c => c.ParentAccountId)
                .MustAsync((parentId, cancellationToken) => accounts.AnyAsync(a => a.Id == parentId, cancellationToken))
                .WithMessage("The selected parent account id is invalid.")
                .OverridePropertyName(LedgerErrors.ParentField));
    }
}
