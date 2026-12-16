// <copyright file="ContractTerms.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;

namespace FatturaFacile.Application.FxHedging.Contracts;

/// <summary>
/// The terms of a contract once the sent fields are merged with the stored ones, and their normalisation (Laravel
/// "FxContractService::normalise"): currencies in capitals, amounts and rates rounded, and the contract rate derived when it is not given.
/// </summary>
/// <param name="CompanyId">The company.</param>
/// <param name="BankCounterpartyId">The bank counterparty.</param>
/// <param name="BankCounterpartyName">The name of the bank counterparty.</param>
/// <param name="ContractCode">The contract code, or <see langword="null"/> when none was given.</param>
/// <param name="InstrumentType">The instrument.</param>
/// <param name="HedgePurpose">The accounting designation.</param>
/// <param name="BuyCurrency">The currency bought.</param>
/// <param name="SellCurrency">The currency sold.</param>
/// <param name="Notional">The notional in the buy currency.</param>
/// <param name="Strike">The contract rate, when given.</param>
/// <param name="Spot">The spot rate at inception.</param>
/// <param name="Points">The swap points, when given.</param>
/// <param name="Cap">The cap of a collar.</param>
/// <param name="Floor">The floor of a collar.</param>
/// <param name="TradeDate">The trade date.</param>
/// <param name="ValueDate">The value date.</param>
/// <param name="MaturityDate">The maturity date.</param>
/// <param name="HedgedItemDescription">The description of the hedged item.</param>
/// <param name="HedgeDocumentation">The hedge documentation.</param>
public sealed record ContractTerms(
    Guid? CompanyId,
    Guid? BankCounterpartyId,
    string? BankCounterpartyName,
    string? ContractCode,
    string InstrumentType,
    string HedgePurpose,
    string BuyCurrency,
    string SellCurrency,
    decimal Notional,
    decimal? Strike,
    decimal? Spot,
    decimal? Points,
    decimal? Cap,
    decimal? Floor,
    DateOnly TradeDate,
    DateOnly ValueDate,
    DateOnly MaturityDate,
    string? HedgedItemDescription,
    string? HedgeDocumentation)
{
    /// <summary>Reads the terms of a new contract, whose required fields the validator has checked.</summary>
    /// <param name="body">The fields.</param>
    /// <returns>The terms.</returns>
    public static ContractTerms From(ContractFields body)
    {
        ArgumentNullException.ThrowIfNull(body);
        return new ContractTerms(
            body.CompanyId.Value,
            body.BankCounterpartyId.Value,
            body.BankCounterpartyName.Value,
            Filled(body.ContractCode.Value),
            body.InstrumentType.Value!,
            body.HedgePurpose.Value!,
            body.BuyCurrency.Value!,
            body.SellCurrency.Value!,
            body.NotionalAmount.Value!.Value,
            body.ForwardStrikeRate.Value,
            body.SpotRateAtInception.Value,
            body.SwapPoints.Value,
            body.OptionCapRate.Value,
            body.OptionFloorRate.Value,
            body.TradeDate.Value!.Value,
            body.ValueDate.Value!.Value,
            body.MaturityDate.Value!.Value,
            body.HedgedItemDescription.Value,
            body.HedgeDocumentation.Value);
    }

    /// <summary>Merges the sent fields over the stored contract: a field that was not sent keeps its value.</summary>
    /// <param name="contract">The stored contract.</param>
    /// <param name="body">The fields.</param>
    /// <returns>The terms.</returns>
    public static ContractTerms Merge(FxDerivativeContract contract, ContractFields body)
    {
        ArgumentNullException.ThrowIfNull(contract);
        ArgumentNullException.ThrowIfNull(body);
        return new ContractTerms(
            body.CompanyId.HasValue ? body.CompanyId.Value : contract.CompanyId,
            body.BankCounterpartyId.HasValue ? body.BankCounterpartyId.Value : contract.BankCounterpartyId,
            body.BankCounterpartyName.HasValue ? body.BankCounterpartyName.Value : contract.BankCounterpartyName,
            body.ContractCode.HasValue ? Filled(body.ContractCode.Value) : contract.ContractCode,
            body.InstrumentType.Or(contract.InstrumentType)!,
            body.HedgePurpose.Or(contract.HedgePurpose)!,
            body.BuyCurrency.Or(contract.BuyCurrency)!,
            body.SellCurrency.Or(contract.SellCurrency)!,
            body.NotionalAmount.HasValue ? body.NotionalAmount.Value!.Value : contract.NotionalAmount,
            body.ForwardStrikeRate.HasValue ? body.ForwardStrikeRate.Value : contract.ForwardStrikeRate,
            body.SpotRateAtInception.HasValue ? body.SpotRateAtInception.Value : contract.SpotRateAtInception,
            body.SwapPoints.HasValue ? body.SwapPoints.Value : contract.SwapPoints,
            body.OptionCapRate.HasValue ? body.OptionCapRate.Value : contract.OptionCapRate,
            body.OptionFloorRate.HasValue ? body.OptionFloorRate.Value : contract.OptionFloorRate,
            body.TradeDate.HasValue ? body.TradeDate.Value!.Value : contract.TradeDate,
            body.ValueDate.HasValue ? body.ValueDate.Value!.Value : contract.ValueDate,
            body.MaturityDate.HasValue ? body.MaturityDate.Value!.Value : contract.MaturityDate,
            body.HedgedItemDescription.HasValue ? body.HedgedItemDescription.Value : contract.HedgedItemDescription,
            body.HedgeDocumentation.HasValue ? body.HedgeDocumentation.Value : contract.HedgeDocumentation);
    }

    /// <summary>Normalises the terms and checks the rules of the instrument.</summary>
    /// <returns>The normalised terms.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">A rule of the instrument is broken.</exception>
    public ContractTerms Normalise()
    {
        var buy = BuyCurrency.ToUpperInvariant();
        var sell = SellCurrency.ToUpperInvariant();
        if (string.Equals(buy, sell, StringComparison.Ordinal))
        {
            throw FxHedgingErrors.CurrenciesMustDiffer();
        }

        if (ValueDate < TradeDate || MaturityDate < ValueDate)
        {
            throw FxHedgingErrors.ContractDatesInvalid();
        }

        if (Notional <= 0m)
        {
            throw FxHedgingErrors.NotionalNotPositive();
        }

        var points = Points ?? 0m;
        var strike = Strike;
        var cap = Cap;
        var floor = Floor;
        if (string.Equals(InstrumentType, FxInstrumentTypes.OptionCollar, StringComparison.Ordinal))
        {
            if (cap is not { } high || floor is not { } low || high < low)
            {
                throw FxHedgingErrors.CollarBoundsInvalid();
            }

            strike ??= (high + low) / 2m;
        }
        else
        {
            cap = null;
            floor = null;
            if (strike is null && Spot is { } spot)
            {
                strike = spot + points;
            }
        }

        if (string.Equals(InstrumentType, FxInstrumentTypes.Swap, StringComparison.Ordinal) && Spot is null)
        {
            throw FxHedgingErrors.SwapNeedsSpot();
        }

        var rate = strike is { } found && found > 0m ? found : throw FxHedgingErrors.StrikeRequired();

        return this with
        {
            BuyCurrency = buy,
            SellCurrency = sell,
            Notional = FxFormat.Money(Notional),
            Strike = FxFormat.Rate(rate),
            Spot = Spot is { } s ? FxFormat.Rate(s) : null,
            Points = FxFormat.Rate(points),
            Cap = cap is { } c ? FxFormat.Rate(c) : null,
            Floor = floor is { } f ? FxFormat.Rate(f) : null,
        };
    }

    /// <summary>Copies the normalised terms to a contract.</summary>
    /// <param name="contract">The contract.</param>
    public void ApplyTo(FxDerivativeContract contract)
    {
        ArgumentNullException.ThrowIfNull(contract);
        contract.AssignCompany(CompanyId);
        contract.BankCounterpartyId = BankCounterpartyId;
        contract.BankCounterpartyName = BankCounterpartyName;
        contract.InstrumentType = InstrumentType;
        contract.HedgePurpose = HedgePurpose;
        contract.BuyCurrency = BuyCurrency;
        contract.SellCurrency = SellCurrency;
        contract.NotionalAmount = Notional;
        contract.ForwardStrikeRate = Strike ?? 0m;
        contract.SpotRateAtInception = Spot;
        contract.SwapPoints = Points ?? 0m;
        contract.OptionCapRate = Cap;
        contract.OptionFloorRate = Floor;
        contract.TradeDate = TradeDate;
        contract.ValueDate = ValueDate;
        contract.MaturityDate = MaturityDate;
        contract.HedgedItemDescription = HedgedItemDescription;
        contract.HedgeDocumentation = HedgeDocumentation;
    }

    private static string? Filled(string? code) => string.IsNullOrWhiteSpace(code) ? null : code;
}
