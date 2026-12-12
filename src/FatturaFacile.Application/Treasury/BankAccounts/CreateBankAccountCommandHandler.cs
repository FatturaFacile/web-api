// <copyright file="CreateBankAccountCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Treasury.BankAccounts;

/// <summary>
/// Handles <see cref="CreateBankAccountCommand"/>.
/// </summary>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateBankAccountCommandHandler(IRepository<BankAccount> bankAccounts, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateBankAccountCommand, BankAccountDto>
{
    /// <inheritdoc/>
    public Task<BankAccountDto> Handle(CreateBankAccountCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BankAccountDto> HandleCoreAsync(CreateBankAccountCommand command, CancellationToken cancellationToken)
    {
        var account = new BankAccount(command.BankName.Value!, command.Iban.Value!);
        account.Configure(command.Currency.Value!, command.GlAccountId.Value, command.IsDefault.Value ?? false, isActive: true);
        account.Describe(new BankAccountDetails(
            command.BranchName.Value,
            command.BicSwift.Value?.ToUpperInvariant(),
            command.QrIban.Value,
            command.QrIid.Value,
            command.BesrId.Value,
            command.PreferredPainVersion.Value,
            command.ReconciliationTolerance.Value,
            command.ReconciliationMaxFee.Value,
            command.AccountNumber.Value,
            command.AccountType.Value ?? BankAccountTypes.Checking,
            command.OverdraftLimit.Value ?? 0m,
            command.CreditLineLimit.Value ?? 0m));
        account.OpenWith(command.OpeningBalance.Value ?? 0m);
        await bankAccounts.AddAsync(account, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return TreasuryPresenter.Present(account);
    }
}
