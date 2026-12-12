// <copyright file="DeleteBankAccountCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Treasury.BankAccounts;

/// <summary>
/// Handles <see cref="DeleteBankAccountCommand"/>.
/// </summary>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteBankAccountCommandHandler(IRepository<BankAccount> bankAccounts, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteBankAccountCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteBankAccountCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteBankAccountCommand command, CancellationToken cancellationToken)
    {
        var account = await bankAccounts.GetByIdAsync(command.BankAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.BankAccountNotFound();
        bankAccounts.Remove(account);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
