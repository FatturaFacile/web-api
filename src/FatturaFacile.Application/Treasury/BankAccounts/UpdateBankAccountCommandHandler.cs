// <copyright file="UpdateBankAccountCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Treasury.BankAccounts;

/// <summary>
/// Handles <see cref="UpdateBankAccountCommand"/>.
/// </summary>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateBankAccountCommandHandler(IRepository<BankAccount> bankAccounts, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateBankAccountCommand, BankAccountDto>
{
    /// <inheritdoc/>
    public Task<BankAccountDto> Handle(UpdateBankAccountCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? Pick(Optional<string?> sent, string? current) => sent.HasValue ? sent.Value : current;

    private static decimal? Pick(Optional<decimal?> sent, decimal? current) => sent.HasValue ? sent.Value : current;

    private static Guid? Pick(Optional<Guid?> sent, Guid? current) => sent.HasValue ? sent.Value : current;

    private async Task<BankAccountDto> HandleCoreAsync(UpdateBankAccountCommand command, CancellationToken cancellationToken)
    {
        var account = await bankAccounts.GetByIdAsync(command.BankAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.BankAccountNotFound();
        if (command.BankName.Value is { } bankName)
        {
            account.Rename(bankName);
        }

        account.Describe(new BankAccountDetails(
            Pick(command.BranchName, account.BranchName),
            Pick(command.BicSwift, account.BicSwift)?.ToUpperInvariant(),
            Pick(command.QrIban, account.QrIban),
            Pick(command.QrIid, account.QrIid),
            Pick(command.BesrId, account.BesrId),
            Pick(command.PreferredPainVersion, account.PreferredPainVersion),
            Pick(command.ReconciliationTolerance, account.ReconciliationTolerance),
            Pick(command.ReconciliationMaxFee, account.ReconciliationMaxFee),
            Pick(command.AccountNumber, account.AccountNumber),
            command.AccountType.Value ?? account.AccountType,
            command.OverdraftLimit.Value ?? account.OverdraftLimit,
            command.CreditLineLimit.Value ?? account.CreditLineLimit));
        account.Configure(
            account.Currency,
            Pick(command.GlAccountId, account.GlAccountId),
            command.IsDefault.Value ?? account.IsDefault,
            command.IsActive.Value ?? account.IsActive);
        bankAccounts.Update(account);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return TreasuryPresenter.Present(account);
    }
}
