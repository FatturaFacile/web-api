// <copyright file="DeleteIntragroupDividendCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Handles <see cref="DeleteIntragroupDividendCommand"/>: a missing dividend (or one of another tenant) is a 404.
/// </summary>
/// <param name="dividends">The dividend repository.</param>
public sealed class DeleteIntragroupDividendCommandHandler(IRepository<IntragroupDividend> dividends)
    : IRequestHandler<DeleteIntragroupDividendCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteIntragroupDividendCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteIntragroupDividendCommand command, CancellationToken cancellationToken)
    {
        var dividend = await dividends.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw ConsolidationErrors.MissingDividend();
        dividends.Remove(dividend);
        return true;
    }
}
