// <copyright file="CreateCashRegisterCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.CashRegisters;

/// <summary>
/// Handles <see cref="CreateCashRegisterCommand"/>.
/// </summary>
/// <param name="registers">The cash registers.</param>
/// <param name="ledgerAccounts">The ledger accounts of the treasury.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateCashRegisterCommandHandler(IRepository<CashRegister> registers, TreasuryLedgerAccounts ledgerAccounts, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateCashRegisterCommand, CashRegisterDto>
{
    /// <inheritdoc/>
    public Task<CashRegisterDto> Handle(CreateCashRegisterCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CashRegisterDto> HandleCoreAsync(CreateCashRegisterCommand command, CancellationToken cancellationToken)
    {
        var account = await ledgerAccounts.ByIdAsync(command.GlAccountId.Value!.Value, "gl_account_id", cancellationToken).ConfigureAwait(false);
        var opening = Math.Round(command.OpeningBalance.Value ?? 0m, 2, MidpointRounding.AwayFromZero);
        var register = new CashRegister(command.Code.Value!, command.Name.Value!, command.Currency.Value!, account, opening);
        await registers.AddAsync(register, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return CashRegisterPresenter.Present(register);
    }
}
