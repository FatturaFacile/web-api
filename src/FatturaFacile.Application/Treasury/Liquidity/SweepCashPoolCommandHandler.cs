// <copyright file="SweepCashPoolCommandHandler.cs" company="Fattura Facile">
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
/// Handles <see cref="SweepCashPoolCommand"/> (Laravel "LiquidityManagementService::executeCashConcentration"): each participating account
/// keeps the target balance floor of the pool and sends the rest to the header account, at the default intercompany interest rate.
/// </summary>
/// <param name="pools">The cash pools.</param>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="transfers">The transfer service.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SweepCashPoolCommandHandler(
    IRepository<CashPool> pools,
    IRepository<BankAccount> bankAccounts,
    IntercompanyTransferService transfers,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SweepCashPoolCommand, CashPoolSweepDto>
{
    /// <inheritdoc/>
    public Task<CashPoolSweepDto> Handle(SweepCashPoolCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.PoolId, cancellationToken);
    }

    private async Task<CashPoolSweepDto> HandleCoreAsync(Guid poolId, CancellationToken cancellationToken)
    {
        var pool = await pools.GetByIdAsync(poolId, cancellationToken).ConfigureAwait(false)
            ?? throw LiquidityErrors.CashPoolNotFound();
        var header = await bankAccounts.GetByIdAsync(pool.HeaderBankAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.BankAccountNotFound();
        var members = await bankAccounts.ListAsync(a => a.Id != header.Id && a.Currency == pool.Currency && a.IsActive, cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var made = new List<IntercompanyFundingDto>();
        foreach (var member in members.OrderBy(a => a.Iban, StringComparer.Ordinal))
        {
            var excess = Math.Round(member.CurrentBalance - pool.TargetBalanceFloor, 2, MidpointRounding.AwayFromZero);
            if (excess <= 0m)
            {
                continue;
            }

            var funding = await transfers.TransferAsync(member, header, excess, today, IntercompanyFunding.DefaultInterestRate, pool.Id, cancellationToken).ConfigureAwait(false);
            made.Add(IntercompanyFundingPresenter.Present(funding));
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new CashPoolSweepDto(made.Count, made);
    }
}
