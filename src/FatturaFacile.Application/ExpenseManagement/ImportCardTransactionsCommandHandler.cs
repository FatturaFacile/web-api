// <copyright file="ImportCardTransactionsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Handles <see cref="ImportCardTransactionsCommand"/>.</summary>
/// <param name="accounts">The cards.</param>
/// <param name="actors">The actors.</param>
/// <param name="reconciliation">The card reconciliation.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ImportCardTransactionsCommandHandler(
    IRepository<ExpenseCardAccount> accounts,
    ExpenseActors actors,
    ExpenseCardReconciliation reconciliation,
    ExpenseCardPresenter presenter)
    : IRequestHandler<ImportCardTransactionsCommand, IReadOnlyList<ExpenseCardTransactionDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ExpenseCardTransactionDto>> Handle(ImportCardTransactionsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ExpenseCardTransactionDto>> HandleCoreAsync(ImportCardTransactionsCommand request, CancellationToken cancellationToken)
    {
        await actors.EnsureReconcilerAsync(cancellationToken).ConfigureAwait(false);
        var account = await accounts.GetByIdAsync(request.CardAccountId!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw ExpenseErrors.CardAccountNotFound();
        var imported = await reconciliation.ImportAsync(account, request.Transactions!, cancellationToken).ConfigureAwait(false);
        var context = await presenter.LoadAsync(imported, cancellationToken).ConfigureAwait(false);
        return [.. imported.Select(row => ExpenseCardPresenter.Present(row, context))];
    }
}
