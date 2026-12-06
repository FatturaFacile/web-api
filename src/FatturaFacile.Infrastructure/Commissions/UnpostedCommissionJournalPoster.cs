// <copyright file="UnpostedCommissionJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Commissions;

namespace FatturaFacile.Infrastructure.Commissions;

/// <summary>
/// Default <see cref="ICommissionJournalPoster"/>: a documented stub that books nothing in the ledger. The general ledger is
/// ported with the accounting slice (B3); until then a statement is accepted as posted without a journal entry, provided the
/// accounts of the commission settings are configured, and refused with the reason Laravel gives when they are not. Register
/// another poster before <see cref="CommissionInfrastructureRegistration.AddCommissionInfrastructure"/> to replace it.
/// </summary>
public sealed class UnpostedCommissionJournalPoster : ICommissionJournalPoster
{
    /// <summary>
    /// The refusal when no expense account is configured.
    /// </summary>
    public const string MissingExpenseAccountReason = "Commission posting refused: configure the commission expense account.";

    /// <summary>
    /// The refusal when no payable account is configured.
    /// </summary>
    public const string MissingPayableAccountReason = "Commission posting refused: configure the commissions payable account.";

    /// <inheritdoc/>
    public Task<CommissionPostingResult> PostAsync(CommissionJournalRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var result = (request.ExpenseAccountId, request.PayableAccountId) switch
        {
            (null, _) => CommissionPostingResult.Refuse(MissingExpenseAccountReason),
            (_, null) => CommissionPostingResult.Refuse(MissingPayableAccountReason),
            _ => CommissionPostingResult.Booked(journalEntryId: null),
        };

        return Task.FromResult(result);
    }
}
