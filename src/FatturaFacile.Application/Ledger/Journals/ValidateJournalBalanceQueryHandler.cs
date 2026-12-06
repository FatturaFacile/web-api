// <copyright file="ValidateJournalBalanceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Handles <see cref="ValidateJournalBalanceQuery"/>.
/// </summary>
public sealed class ValidateJournalBalanceQueryHandler : IRequestHandler<ValidateJournalBalanceQuery, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(ValidateJournalBalanceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromResult(JournalPostingService.ValidateBalance(request.Lines));
    }
}
