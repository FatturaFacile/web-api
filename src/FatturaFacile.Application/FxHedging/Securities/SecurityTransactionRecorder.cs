// <copyright file="SecurityTransactionRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Accounting;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>
/// The securities ledger (Laravel "RecordSecurityTransactionHandler"). A purchase raises the position at the weighted average price; a sale realises
/// the result against that average cost; a coupon is income net of the withholding tax of the jurisdiction (Italy 12.5% on government bonds and 26%
/// on other securities, Switzerland 35% Verrechnungssteuer); a redemption closes the position at the redemption price; a year-end valuation sets the
/// market price. The unrealised result and the accrued coupon (rateo) of the position are recomputed after every movement.
/// </summary>
/// <param name="holdings">The positions.</param>
/// <param name="transactions">The movements.</param>
/// <param name="profile">The tenant profile.</param>
/// <param name="strategies">The accounting strategies.</param>
public sealed class SecurityTransactionRecorder(
    IRepository<FxSecuritiesHolding> holdings,
    IRepository<FxSecuritiesTransaction> transactions,
    FxTenantProfile profile,
    FxAccountingStrategies strategies)
{
    /// <summary>Books a movement; the caller saves the unit of work.</summary>
    /// <param name="movement">The movement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The movement and the position as they are after it.</returns>
    /// <exception cref="EntityNotFoundException">The position does not exist.</exception>
    /// <exception cref="BusinessRuleViolationException">The movement breaks a rule of the ledger.</exception>
    public Task<(FxSecuritiesTransaction Transaction, FxSecuritiesHolding Holding)> RecordAsync(SecurityMovement movement, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(movement);
        return RecordCoreAsync(movement, cancellationToken);
    }

    private static void Buy(FxSecuritiesHolding holding, SecurityMovement movement, FxSecuritiesTransaction transaction)
    {
        var (quantity, price) = QuantityAndPrice(movement);
        var gross = FxSecuritiesMath.Amount(holding.AssetClass, quantity, price);
        holding.AveragePurchasePrice = FxSecuritiesMath.AveragePrice(holding.QuantityNominal, holding.AveragePurchasePrice, quantity, price);
        holding.QuantityNominal = FxSecuritiesMath.Quantity(holding.QuantityNominal + quantity);
        holding.PurchaseDate ??= movement.TradeDate;
        holding.Status = FxHoldingStatuses.Open;
        if (holding.PriceDate is not { } priceDate || priceDate <= movement.TradeDate)
        {
            holding.CurrentMarketPrice = price;
            holding.PriceDate = movement.TradeDate;
        }

        transaction.Quantity = quantity;
        transaction.Price = price;
        transaction.GrossAmount = gross;
        transaction.NetAmount = FxFormat.Money(-(gross + transaction.Fees + transaction.AccruedInterest));
    }

    private static void Sell(FxSecuritiesHolding holding, SecurityMovement movement, FxSecuritiesTransaction transaction)
    {
        var (quantity, price) = QuantityAndPrice(movement);
        AssertHeld(holding, quantity);
        var gross = FxSecuritiesMath.Amount(holding.AssetClass, quantity, price);
        var cost = FxSecuritiesMath.Amount(holding.AssetClass, quantity, holding.AveragePurchasePrice);
        var realised = FxFormat.Money(gross - transaction.Fees - cost);
        Reduce(holding, quantity);
        holding.RealizedPnl = FxFormat.Money(holding.RealizedPnl + realised);
        holding.IncomeReceived = FxFormat.Money(holding.IncomeReceived + transaction.AccruedInterest);
        holding.CurrentMarketPrice = price;
        holding.PriceDate = movement.TradeDate;
        transaction.Quantity = quantity;
        transaction.Price = price;
        transaction.GrossAmount = gross;
        transaction.NetAmount = FxFormat.Money(gross - transaction.Fees + transaction.AccruedInterest);
        transaction.RealizedPnl = realised;
    }

    private static void Redeem(FxSecuritiesHolding holding, SecurityMovement movement, FxSecuritiesTransaction transaction)
    {
        var quantity = movement.Quantity is { } given ? FxSecuritiesMath.Quantity(given) : holding.QuantityNominal;
        AssertHeld(holding, quantity);
        decimal price;
        if (movement.Price is { } quoted)
        {
            price = FxSecuritiesMath.Price(quoted);
        }
        else
        {
            // Without a price a percent-quoted security is redeemed at par.
            price = FxSecuritiesMath.IsQuotedInPercent(holding.AssetClass) ? 100m : throw FxHedgingErrors.PriceRequired();
        }

        var gross = FxSecuritiesMath.Amount(holding.AssetClass, quantity, price);
        var cost = FxSecuritiesMath.Amount(holding.AssetClass, quantity, holding.AveragePurchasePrice);
        var realised = FxFormat.Money(gross - transaction.Fees - cost);
        Reduce(holding, quantity);
        holding.RealizedPnl = FxFormat.Money(holding.RealizedPnl + realised);
        holding.CurrentMarketPrice = price;
        holding.PriceDate = movement.TradeDate;
        transaction.Quantity = quantity;
        transaction.Price = price;
        transaction.GrossAmount = gross;
        transaction.NetAmount = FxFormat.Money(gross - transaction.Fees);
        transaction.RealizedPnl = realised;
    }

    private static void Value(FxSecuritiesHolding holding, SecurityMovement movement, FxSecuritiesTransaction transaction)
    {
        var price = movement.Price is { } given ? FxSecuritiesMath.Price(given) : throw FxHedgingErrors.PriceRequired();
        holding.CurrentMarketPrice = price;
        holding.PriceDate = movement.TradeDate;
        transaction.Quantity = holding.QuantityNominal;
        transaction.Price = price;
        transaction.GrossAmount = FxSecuritiesMath.Amount(holding.AssetClass, holding.QuantityNominal, price);
        transaction.NetAmount = 0m;
    }

    private static (decimal Quantity, decimal Price) QuantityAndPrice(SecurityMovement movement)
    {
        if (movement.Quantity is not { } rawQuantity || movement.Price is not { } rawPrice)
        {
            throw FxHedgingErrors.QuantityAndPriceRequired();
        }

        var quantity = FxSecuritiesMath.Quantity(rawQuantity);
        var price = FxSecuritiesMath.Price(rawPrice);
        return quantity <= 0m || price < 0m ? throw FxHedgingErrors.QuantityAndPriceRequired() : (quantity, price);
    }

    private static void AssertHeld(FxSecuritiesHolding holding, decimal quantity)
    {
        if (quantity <= 0m || quantity > holding.QuantityNominal)
        {
            throw FxHedgingErrors.QuantityExceedsHolding(holding.QuantityNominal.ToString("0.0000", System.Globalization.CultureInfo.InvariantCulture));
        }
    }

    private static void Reduce(FxSecuritiesHolding holding, decimal quantity)
    {
        holding.QuantityNominal = FxSecuritiesMath.Quantity(holding.QuantityNominal - quantity);
        if (holding.QuantityNominal == 0m)
        {
            holding.Status = FxHoldingStatuses.Closed;
        }
    }

    private async Task<(FxSecuritiesTransaction Transaction, FxSecuritiesHolding Holding)> RecordCoreAsync(SecurityMovement movement, CancellationToken cancellationToken)
    {
        var holding = await holdings.GetByIdAsync(movement.HoldingId, cancellationToken).ConfigureAwait(false) ?? throw FxHedgingErrors.HoldingNotFound();
        var transaction = new FxSecuritiesTransaction
        {
            HoldingId = holding.Id,
            TransactionType = movement.Type,
            TradeDate = movement.TradeDate,
            Fees = FxFormat.Money(movement.Fees),
            AccruedInterest = FxFormat.Money(movement.AccruedInterest),
            Notes = movement.Notes,
        };
        switch (movement.Type)
        {
            case FxSecurityTransactionTypes.Buy:
                Buy(holding, movement, transaction);
                break;
            case FxSecurityTransactionTypes.Sell:
                Sell(holding, movement, transaction);
                break;
            case FxSecurityTransactionTypes.CouponReceipt:
                await CouponAsync(holding, movement, transaction, cancellationToken).ConfigureAwait(false);
                break;
            case FxSecurityTransactionTypes.MaturityRedemption:
                Redeem(holding, movement, transaction);
                break;
            default:
                Value(holding, movement, transaction);
                break;
        }

        await transactions.AddAsync(transaction, cancellationToken).ConfigureAwait(false);
        FxSecuritiesMath.Refresh(holding, movement.TradeDate);
        holdings.Update(holding);
        return (transaction, holding);
    }

    private async Task CouponAsync(FxSecuritiesHolding holding, SecurityMovement movement, FxSecuritiesTransaction transaction, CancellationToken cancellationToken)
    {
        if (movement.Amount is not { } amount || amount <= 0m)
        {
            throw FxHedgingErrors.CouponAmountRequired();
        }

        var gross = FxFormat.Money(amount);
        if (holding.QuantityNominal <= 0m)
        {
            throw FxHedgingErrors.HoldingClosed();
        }

        var tax = await TaxAsync(holding, movement, gross, cancellationToken).ConfigureAwait(false);
        holding.IncomeReceived = FxFormat.Money(holding.IncomeReceived + gross);
        transaction.Quantity = holding.QuantityNominal;
        transaction.Price = 0m;
        transaction.GrossAmount = gross;
        transaction.WithholdingTax = tax;
        transaction.NetAmount = FxFormat.Money(gross - tax - transaction.Fees);
    }

    private async Task<decimal> TaxAsync(FxSecuritiesHolding holding, SecurityMovement movement, decimal gross, CancellationToken cancellationToken)
    {
        if (movement.WithholdingTax is { } given)
        {
            return FxFormat.Money(given);
        }

        var facts = await profile.LoadAsync(cancellationToken).ConfigureAwait(false);
        return FxAccountingStrategies.Supports(facts.Jurisdiction) ? strategies.ForJurisdiction(facts.Jurisdiction).WithholdingOnSecurityIncome(holding.AssetClass, gross).Amount : 0m;
    }
}
