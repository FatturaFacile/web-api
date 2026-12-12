// <copyright file="GetBankAccountQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Treasury.BankAccounts;

/// <summary>
/// Handles <see cref="GetBankAccountQuery"/>.
/// </summary>
/// <param name="bankAccounts">The bank accounts.</param>
public sealed class GetBankAccountQueryHandler(IRepository<BankAccount> bankAccounts) : IRequestHandler<GetBankAccountQuery, BankAccountDto>
{
    /// <inheritdoc/>
    public Task<BankAccountDto> Handle(GetBankAccountQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BankAccountDto> HandleCoreAsync(GetBankAccountQuery query, CancellationToken cancellationToken)
    {
        var account = await bankAccounts.GetByIdAsync(query.BankAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.BankAccountNotFound();
        return TreasuryPresenter.Present(account);
    }
}
