// <copyright file="MatchReconciliationLineCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.Reconciliations;

/// <summary>
/// Validates <see cref="MatchReconciliationLineCommand"/>, worded like the Laravel rules of "BankReconciliationController::matchManually".
/// </summary>
public sealed class MatchReconciliationLineCommandValidator : AbstractValidator<MatchReconciliationLineCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MatchReconciliationLineCommandValidator"/> class.
    /// </summary>
    /// <param name="reconciliations">The reconciliations.</param>
    public MatchReconciliationLineCommandValidator(IRepository<BankReconciliation> reconciliations)
    {
        ArgumentNullException.ThrowIfNull(reconciliations);
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "bank_reconciliation_id", command.BankReconciliationId, Presence.Required);
            ContractRules.Text(failures, "matched_entity_type", command.MatchedEntityType, Presence.Required, ReconciliationMatch.EntityTypeMaxLength);
            _ = ContractRules.Filled(failures, "matched_entity_id", command.MatchedEntityId, Presence.Required);
            _ = ContractRules.Filled(failures, "allocated_amount", command.AllocatedAmount, Presence.Optional);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.BankReconciliationId.Value is { } id && !await reconciliations.AnyAsync(r => r.Id == id, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "bank_reconciliation_id", $"The selected {ContractRules.Label("bank_reconciliation_id")} is invalid.");
            }
        });
    }
}
