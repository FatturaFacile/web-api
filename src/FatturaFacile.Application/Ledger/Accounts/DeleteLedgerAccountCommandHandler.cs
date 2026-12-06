// <copyright file="DeleteLedgerAccountCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Accounts;

/// <summary>
/// Handles <see cref="DeleteLedgerAccountCommand"/> (Laravel "ChartOfAccountService::delete").
/// </summary>
/// <param name="accounts">The account repository.</param>
/// <param name="postings">The posting checker.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteLedgerAccountCommandHandler(IRepository<LedgerAccount> accounts, IAccountPostingChecker postings, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteLedgerAccountCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteLedgerAccountCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteLedgerAccountCommand command, CancellationToken cancellationToken)
    {
        var account = await accounts.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw LedgerErrors.AccountMissing();
        if (await postings.HasPostingsAsync(account.Id, cancellationToken).ConfigureAwait(false))
        {
            throw LedgerErrors.HasPostings(account.AccountCode);
        }

        if (await accounts.AnyAsync(a => a.ParentAccountId == account.Id, cancellationToken).ConfigureAwait(false))
        {
            throw LedgerErrors.HasSubAccounts(account.AccountCode);
        }

        if (await postings.IsDefaultPostingAccountAsync(account.Id, cancellationToken).ConfigureAwait(false))
        {
            throw LedgerErrors.IsDefaultPosting(account.AccountCode);
        }

        accounts.Remove(account);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
