// <copyright file="DeleteIntragroupTransactionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Handles <see cref="DeleteIntragroupTransactionCommand"/>: a missing transaction (or one of another tenant) is a 404.
/// </summary>
/// <param name="transactions">The transaction repository.</param>
public sealed class DeleteIntragroupTransactionCommandHandler(IRepository<IntragroupTransaction> transactions)
    : IRequestHandler<DeleteIntragroupTransactionCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteIntragroupTransactionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteIntragroupTransactionCommand command, CancellationToken cancellationToken)
    {
        var transaction = await transactions.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw ConsolidationErrors.MissingTransaction();
        transactions.Remove(transaction);
        return true;
    }
}
