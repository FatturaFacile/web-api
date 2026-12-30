// <copyright file="HoldingWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>Registers and changes the positions of the portfolio (Laravel "SecuritiesService::create", "update" and "attributes").</summary>
/// <param name="holdings">The positions.</param>
/// <param name="companies">The companies.</param>
/// <param name="accounts">The bank accounts.</param>
/// <param name="clock">The clock.</param>
public sealed class HoldingWriter(
    IRepository<FxSecuritiesHolding> holdings,
    IRepository<Company> companies,
    IRepository<BankAccount> accounts,
    IDateTimeProvider clock)
{
    /// <summary>Adds an open position without quantity to the unit of work.</summary>
    /// <param name="body">The validated fields.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The position; the caller saves the unit of work.</returns>
    /// <exception cref="BusinessRuleViolationException">The ISIN is not valid.</exception>
    /// <exception cref="EntityNotFoundException">The company or the bank account does not exist.</exception>
    public Task<FxSecuritiesHolding> CreateAsync(HoldingFields body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return CreateCoreAsync(body, cancellationToken);
    }

    /// <summary>Changes the master data of a position and recomputes its valuation; the caller saves the unit of work.</summary>
    /// <param name="id">The position.</param>
    /// <param name="body">The validated fields.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed position.</returns>
    /// <exception cref="EntityNotFoundException">The position, the company or the bank account does not exist.</exception>
    /// <exception cref="BusinessRuleViolationException">The ISIN is not valid.</exception>
    public Task<FxSecuritiesHolding> UpdateAsync(Guid id, HoldingFields body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return UpdateCoreAsync(id, body, cancellationToken);
    }

    private static decimal? Rounded(decimal? rate) => rate is { } value ? FxFormat.Round(value, FxFormat.PercentDecimals) : null;

    private async Task<FxSecuritiesHolding> CreateCoreAsync(HoldingFields body, CancellationToken cancellationToken)
    {
        var holding = new FxSecuritiesHolding { Status = FxHoldingStatuses.Open };
        await ApplyAsync(holding, body, cancellationToken).ConfigureAwait(false);
        await holdings.AddAsync(holding, cancellationToken).ConfigureAwait(false);
        return holding;
    }

    private async Task<FxSecuritiesHolding> UpdateCoreAsync(Guid id, HoldingFields body, CancellationToken cancellationToken)
    {
        var holding = await holdings.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw FxHedgingErrors.HoldingNotFound();
        await ApplyAsync(holding, body, cancellationToken).ConfigureAwait(false);
        FxSecuritiesMath.Refresh(holding, DateOnly.FromDateTime(clock.UtcNow));
        holdings.Update(holding);
        return holding;
    }

    private async Task ApplyAsync(FxSecuritiesHolding holding, HoldingFields body, CancellationToken cancellationToken)
    {
        var isin = FxIsin.Normalise(body.IsinCode.Or(holding.IsinCode));
        if (!FxIsin.IsValid(isin))
        {
            throw FxHedgingErrors.IsinInvalid(isin);
        }

        var companyId = body.CompanyId.HasValue ? body.CompanyId.Value : holding.CompanyId;
        if (companyId is { } company && !await companies.AnyAsync(c => c.Id == company, cancellationToken).ConfigureAwait(false))
        {
            throw FxHedgingErrors.CompanyNotFound();
        }

        var accountId = body.CustodyBankAccountId.HasValue ? body.CustodyBankAccountId.Value : holding.CustodyBankAccountId;
        if (accountId is { } account && !await accounts.AnyAsync(a => a.Id == account, cancellationToken).ConfigureAwait(false))
        {
            throw FxHedgingErrors.BankAccountNotFound();
        }

        // The request may send only one of the two dates: the order is checked against what is stored
        var purchased = body.PurchaseDate.HasValue ? body.PurchaseDate.Value : holding.PurchaseDate;
        var maturing = body.MaturityDate.HasValue ? body.MaturityDate.Value : holding.MaturityDate;
        if (maturing < purchased)
        {
            throw RequestValidationException.ForField("maturity_date", "The maturity date field must be a date after or equal to purchase date.");
        }

        holding.AssignCompany(companyId);
        holding.CustodyBankAccountId = accountId;
        holding.IsinCode = isin;
        holding.SecurityName = body.SecurityName.Or(holding.SecurityName)!;
        holding.IssuerName = body.IssuerName.HasValue ? body.IssuerName.Value : holding.IssuerName;
        holding.Currency = body.Currency.Or(holding.Currency)!.ToUpperInvariant();
        holding.AssetClass = body.AssetClass.Or(holding.AssetClass)!;
        holding.CouponRate = body.CouponRate.HasValue ? Rounded(body.CouponRate.Value) : holding.CouponRate;
        holding.CouponFrequency = (body.CouponFrequency.HasValue ? body.CouponFrequency.Value : holding.CouponFrequency) ?? FxCouponFrequencies.None;
        holding.PurchaseDate = purchased;
        holding.MaturityDate = maturing;
    }
}
