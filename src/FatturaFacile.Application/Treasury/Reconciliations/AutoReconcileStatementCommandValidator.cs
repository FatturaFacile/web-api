// <copyright file="AutoReconcileStatementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.Reconciliations;

/// <summary>
/// Validates <see cref="AutoReconcileStatementCommand"/>, worded like the Laravel "RunReconciliationRequest".
/// </summary>
public sealed class AutoReconcileStatementCommandValidator : AbstractValidator<AutoReconcileStatementCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AutoReconcileStatementCommandValidator"/> class.
    /// </summary>
    /// <param name="statements">The statements.</param>
    public AutoReconcileStatementCommandValidator(IRepository<BankStatement> statements)
    {
        ArgumentNullException.ThrowIfNull(statements);
        this.Check((command, failures) => _ = ContractRules.Filled(failures, "bank_statement_id", command.BankStatementId, Presence.Required));
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.BankStatementId.Value is { } id && !await statements.AnyAsync(s => s.Id == id, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "bank_statement_id", $"The selected {ContractRules.Label("bank_statement_id")} is invalid.");
            }
        });
    }
}
