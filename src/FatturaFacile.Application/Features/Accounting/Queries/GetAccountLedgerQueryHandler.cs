// <copyright file="GetAccountLedgerQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Accounting;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Features.Accounting.Queries;

/// <summary>
/// Builds the account ledger of an account from the posted entries of the module journal for the ledger book.
/// </summary>
/// <param name="journal">The desktop prima nota on the module journal.</param>
/// <param name="accounts">The ledger account repository.</param>
public sealed class GetAccountLedgerQueryHandler(DesktopJournal journal, IRepository<LedgerAccount> accounts) : IRequestHandler<GetAccountLedgerQuery, AccountLedgerResult?>
{
    /// <inheritdoc/>
    public Task<AccountLedgerResult?> Handle(GetAccountLedgerQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var account = LedgerAccounts.Load(accounts).FirstOrDefault(a => a.Id == request.AccountId);
        if (account is null)
        {
            return Task.FromResult<AccountLedgerResult?>(null);
        }

        var movements = journal.Movements(request.AccountId, request.Ledger, request.To);

        return Task.FromResult<AccountLedgerResult?>(AccountLedgerCalculator.Calculate(account, movements, request.From, request.To, request.Page, request.PerPage));
    }
}
