// <copyright file="CashPoolWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.FxHedging.Accounting;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.FxHedging.CashPools;

/// <summary>Creates and changes the cash pool structures (Laravel "CashPoolService::create", "update" and "poolAttributes").</summary>
/// <param name="pools">The pools.</param>
/// <param name="reader">The pool reader.</param>
public sealed class CashPoolWriter(IRepository<FxCashPool> pools, CashPoolReader reader)
{
    private const string DefaultSchedule = /*lang=json,strict*/ "{\"frequency\":\"calendar_quarter\"}";

    /// <summary>Adds a draft pool to the unit of work.</summary>
    /// <param name="body">The validated fields.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The pool; the caller saves the unit of work.</returns>
    /// <exception cref="EntityNotFoundException">The holding company or the master account does not exist.</exception>
    /// <exception cref="BusinessRuleViolationException">The jurisdiction has no rule set, or a rule of the pool is broken.</exception>
    /// <exception cref="ConflictException">The pool code is already used.</exception>
    public Task<FxCashPool> CreateAsync(CashPoolFields body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return CreateCoreAsync(body, cancellationToken);
    }

    /// <summary>Changes a pool that is not closed; the caller saves the unit of work.</summary>
    /// <param name="id">The pool.</param>
    /// <param name="body">The validated fields.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed pool.</returns>
    /// <exception cref="EntityNotFoundException">The pool or the master account does not exist.</exception>
    /// <exception cref="BusinessRuleViolationException">The pool is closed, or a rule of the pool is broken.</exception>
    public Task<FxCashPool> UpdateAsync(Guid id, CashPoolFields body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return UpdateCoreAsync(id, body, cancellationToken);
    }

    private static void Apply(FxCashPool pool, CashPoolFields body)
    {
        var type = body.PoolingType.Or(pool.PoolingType)!;
        var target = FxFormat.Money(body.TargetBalanceAmount.HasValue ? body.TargetBalanceAmount.Value ?? 0m : pool.TargetBalanceAmount);
        if (string.Equals(type, FxPoolingTypes.TargetBalancing, StringComparison.Ordinal) && target < 0m)
        {
            throw FxHedgingErrors.TargetBalanceInvalid();
        }

        pool.GroupHoldingCompanyId = body.GroupHoldingCompanyId.HasValue ? body.GroupHoldingCompanyId.Value!.Value : pool.GroupHoldingCompanyId;
        pool.PoolName = body.PoolName.Or(pool.PoolName)!;
        pool.Currency = body.Currency.Or(pool.Currency)!.ToUpperInvariant();
        pool.HeaderMasterAccountId = body.HeaderMasterAccountId.HasValue ? body.HeaderMasterAccountId.Value!.Value : pool.HeaderMasterAccountId;
        pool.PoolingType = type;
        pool.TargetBalanceAmount = target;
        pool.LendingRateRule = body.IntercompanyLendingRateRule.Value?.ToRule().ToJson() ?? pool.LendingRateRule;
        pool.BorrowingRateRule = body.IntercompanyBorrowingRateRule.Value?.ToRule().ToJson() ?? pool.BorrowingRateRule;
        pool.DayCountConvention = (body.DayCountConvention.HasValue ? body.DayCountConvention.Value : pool.DayCountConvention) ?? FxDayCountConventions.Act360;
        pool.QuarterLiquidationSchedule = body.QuarterLiquidationSchedule.HasValue
            ? body.QuarterLiquidationSchedule.Value?.GetRawText() ?? DefaultSchedule
            : pool.QuarterLiquidationSchedule ?? DefaultSchedule;
        pool.SafeHarbourEnforcement = (body.SafeHarbourEnforcement.HasValue ? body.SafeHarbourEnforcement.Value : pool.SafeHarbourEnforcement) ?? FxSafeHarbourEnforcements.Warn;
    }

    private async Task<FxCashPool> CreateCoreAsync(CashPoolFields body, CancellationToken cancellationToken)
    {
        var pool = new FxCashPool { Status = FxPoolStatuses.Draft };
        Apply(pool, body);
        var jurisdiction = await reader.CompanyJurisdictionAsync(pool.GroupHoldingCompanyId, cancellationToken).ConfigureAwait(false);
        if (!FxAccountingStrategies.Supports(jurisdiction))
        {
            throw FxHedgingErrors.UnsupportedJurisdiction(jurisdiction);
        }

        await AssertHeaderAccountAsync(pool.HeaderMasterAccountId, pool.Currency, cancellationToken).ConfigureAwait(false);
        var next = await pools.CountAsync(predicate: null, cancellationToken).ConfigureAwait(false) + 1;
        var code = string.IsNullOrWhiteSpace(body.PoolCode.Value) ? string.Create(CultureInfo.InvariantCulture, $"POOL-{next:0000}") : body.PoolCode.Value;
        if (await pools.AnyAsync(p => p.PoolCode == code, cancellationToken).ConfigureAwait(false))
        {
            throw FxHedgingErrors.PoolCodeTaken(code);
        }

        pool.PoolCode = code;
        await pools.AddAsync(pool, cancellationToken).ConfigureAwait(false);
        return pool;
    }

    private async Task<FxCashPool> UpdateCoreAsync(Guid id, CashPoolFields body, CancellationToken cancellationToken)
    {
        var pool = await reader.FindAsync(id, cancellationToken).ConfigureAwait(false);
        if (string.Equals(pool.Status, FxPoolStatuses.Closed, StringComparison.Ordinal))
        {
            throw FxHedgingErrors.PoolClosed();
        }

        var currency = pool.Currency;
        Apply(pool, body);
        if (!string.Equals(pool.Currency, currency, StringComparison.Ordinal) && await reader.HasHistoryAsync(pool.Id, cancellationToken).ConfigureAwait(false))
        {
            throw FxHedgingErrors.PoolCurrencyLocked();
        }

        await AssertHeaderAccountAsync(pool.HeaderMasterAccountId, pool.Currency, cancellationToken).ConfigureAwait(false);
        pools.Update(pool);
        return pool;
    }

    private async Task AssertHeaderAccountAsync(Guid accountId, string currency, CancellationToken cancellationToken)
    {
        var account = await reader.AccountAsync(accountId, cancellationToken).ConfigureAwait(false) ?? throw FxHedgingErrors.BankAccountNotFound();
        var actual = account.Currency.ToUpperInvariant();
        if (!string.Equals(actual, currency.ToUpperInvariant(), StringComparison.Ordinal))
        {
            throw FxHedgingErrors.HeaderCurrencyMismatch(currency.ToUpperInvariant(), actual);
        }
    }
}
