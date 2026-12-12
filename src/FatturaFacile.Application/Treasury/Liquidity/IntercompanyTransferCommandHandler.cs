// <copyright file="IntercompanyTransferCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.Liquidity;

/// <summary>
/// Handles <see cref="IntercompanyTransferCommand"/> (Laravel "LiquidityController::intercompanyTransfer").
/// </summary>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="transfers">The transfer service.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class IntercompanyTransferCommandHandler(IRepository<BankAccount> bankAccounts, IntercompanyTransferService transfers, ITenantCalendar calendar, IUnitOfWork unitOfWork)
    : IRequestHandler<IntercompanyTransferCommand, IntercompanyFundingDto>
{
    /// <inheritdoc/>
    public Task<IntercompanyFundingDto> Handle(IntercompanyTransferCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyFundingDto> HandleCoreAsync(IntercompanyTransferCommand command, CancellationToken cancellationToken)
    {
        var source = await bankAccounts.GetByIdAsync(command.SourceBankAccountId.Value!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.BankAccountNotFound();
        var destination = await bankAccounts.GetByIdAsync(command.DestinationBankAccountId.Value!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.BankAccountNotFound();
        var date = command.TransferDate.Value ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var amount = Math.Round(command.Amount.Value!.Value, 2, MidpointRounding.AwayFromZero);
        var rate = command.IntercompanyInterestRate.Value ?? IntercompanyFunding.DefaultInterestRate;
        var funding = await transfers.TransferAsync(source, destination, amount, date, rate, command.CashPoolId.Value, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return IntercompanyFundingPresenter.Present(funding);
    }
}
