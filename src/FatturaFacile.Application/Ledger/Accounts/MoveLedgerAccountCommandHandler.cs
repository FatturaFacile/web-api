// <copyright file="MoveLedgerAccountCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Accounts;

/// <summary>
/// Handles <see cref="MoveLedgerAccountCommand"/> (Laravel "ChartOfAccountService::move"): refuses a cycle and refreshes the depth
/// and the path of the whole subtree.
/// </summary>
/// <param name="accounts">The account repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="presenter">The account presenter.</param>
public sealed class MoveLedgerAccountCommandHandler(IRepository<LedgerAccount> accounts, IUnitOfWork unitOfWork, LedgerAccountPresenter presenter)
    : IRequestHandler<MoveLedgerAccountCommand, LedgerAccountDto>
{
    /// <inheritdoc/>
    public Task<LedgerAccountDto> Handle(MoveLedgerAccountCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LedgerAccountDto> HandleCoreAsync(MoveLedgerAccountCommand command, CancellationToken cancellationToken)
    {
        var account = await accounts.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw LedgerErrors.AccountMissing();
        var all = await accounts.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var parents = all.GroupBy(a => a.Id).ToDictionary(g => g.Key, g => g.First().ParentAccountId);
        if (command.ParentAccountId is { } wanted && AccountHierarchy.CreatesCycle(account.Id, wanted, parents))
        {
            throw LedgerErrors.ParentCycle();
        }

        account.PlaceUnder(command.ParentAccountId is { } parentId ? all.FirstOrDefault(a => a.Id == parentId) : null);
        foreach (var descendant in AccountHierarchy.RefreshSubtree(account, all))
        {
            accounts.Update(descendant);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(account, cancellationToken).ConfigureAwait(false);
    }
}
