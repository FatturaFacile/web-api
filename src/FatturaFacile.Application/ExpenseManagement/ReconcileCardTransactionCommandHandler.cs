// <copyright file="ReconcileCardTransactionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Handles <see cref="ReconcileCardTransactionCommand"/>.</summary>
/// <param name="transactions">The statement lines.</param>
/// <param name="actors">The actors.</param>
/// <param name="reconciliation">The card reconciliation.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ReconcileCardTransactionCommandHandler(
    IRepository<ExpenseCardTransaction> transactions,
    ExpenseActors actors,
    ExpenseCardReconciliation reconciliation,
    ExpenseCardPresenter presenter)
    : IRequestHandler<ReconcileCardTransactionCommand, ExpenseCardTransactionDto>
{
    /// <summary>The action that matches expense lines.</summary>
    public const string Match = "match";

    /// <summary>The action that releases the matched expense lines.</summary>
    public const string Unmatch = "unmatch";

    /// <summary>The action that ignores the statement line.</summary>
    public const string Ignore = "ignore";

    /// <summary>The action that disputes the statement line.</summary>
    public const string Dispute = "dispute";

    /// <summary>Gets the accepted actions.</summary>
    public static IReadOnlyList<string> Actions { get; } = [Match, Unmatch, Ignore, Dispute];

    /// <inheritdoc/>
    public Task<ExpenseCardTransactionDto> Handle(ReconcileCardTransactionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ExpenseCardTransactionDto> HandleCoreAsync(ReconcileCardTransactionCommand request, CancellationToken cancellationToken)
    {
        await actors.EnsureReconcilerAsync(cancellationToken).ConfigureAwait(false);
        var userId = actors.RequireUserId();
        var transaction = await transactions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw ExpenseErrors.CardTransactionNotFound();
        var updated = request.Action switch
        {
            Match => await reconciliation.MatchAsync(transaction, request.Matches ?? [], userId, cancellationToken).ConfigureAwait(false),
            Unmatch => await reconciliation.UnmatchAsync(transaction, userId, cancellationToken).ConfigureAwait(false),
            Ignore => await reconciliation.MarkAsync(transaction, ExpenseReconciliationStatuses.Ignored, cancellationToken).ConfigureAwait(false),
            Dispute => await reconciliation.MarkAsync(transaction, ExpenseReconciliationStatuses.Disputed, cancellationToken).ConfigureAwait(false),
            _ => throw ExpenseErrors.InvalidTransition(transaction.Status, request.Action!),
        };
        var context = await presenter.LoadAsync([updated], cancellationToken).ConfigureAwait(false);
        return ExpenseCardPresenter.Present(updated, context);
    }
}
