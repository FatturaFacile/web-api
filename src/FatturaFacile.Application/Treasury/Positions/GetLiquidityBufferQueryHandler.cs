// <copyright file="GetLiquidityBufferQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Treasury.Positions;

/// <summary>
/// Handles <see cref="GetLiquidityBufferQuery"/>: the bank accounts in credit and the overdrafts, with no conversion between
/// currencies, as the Laravel "TreasuryPositionService::calculateLiquidityBuffer" does.
/// </summary>
/// <param name="bankAccounts">The bank accounts.</param>
public sealed class GetLiquidityBufferQueryHandler(IRepository<BankAccount> bankAccounts) : IRequestHandler<GetLiquidityBufferQuery, LiquidityBufferDto>
{
    /// <inheritdoc/>
    public Task<LiquidityBufferDto> Handle(GetLiquidityBufferQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<LiquidityBufferDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var accounts = await bankAccounts.ListAsync(a => a.IsActive, cancellationToken).ConfigureAwait(false);
        var totalCash = accounts.Where(a => a.CurrentBalance >= 0m).Sum(a => a.CurrentBalance);
        var overdraft = accounts.Where(a => a.CurrentBalance < 0m).Sum(a => -a.CurrentBalance);
        const decimal blocked = 0m;
        return new LiquidityBufferDto(totalCash, Math.Max(0m, totalCash - blocked), blocked, overdraft, GetIntradayPositionQueryHandler.BaseCurrency);
    }
}
