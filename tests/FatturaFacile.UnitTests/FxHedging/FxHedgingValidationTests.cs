// <copyright file="FxHedgingValidationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.AccountMappings;
using FatturaFacile.Application.FxHedging.Contracts;
using FatturaFacile.Application.FxHedging.MarketRates;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.FxHedging;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.FxHedging;

/// <summary>The field rules of the FX hedging requests.</summary>
public sealed class FxHedgingValidationTests
{
    private static readonly DateOnly Day = new(2026, 1, 10);

    [Fact]
    public void Rate_IsAccepted_WhenTheFieldsAreRight()
    {
        var command = Rate();

        Assert.True(new CreateMarketRateCommandValidator().Validate(command).IsValid);
    }

    [Fact]
    public void Rate_IsRefused_WhenFieldsAreMissingOrWrong()
    {
        var empty = new CreateMarketRateCommandValidator().Validate(new CreateMarketRateCommand());
        var wrong = new CreateMarketRateCommandValidator().Validate(Rate() with
        {
            BaseCurrency = new Optional<string?>("EU"),
            QuoteCurrency = new Optional<string?>("E1R"),
            Rate = new Optional<decimal?>(0m),
            TenorDays = new Optional<int?>(4000),
        });
        var same = new CreateMarketRateCommandValidator().Validate(Rate() with { QuoteCurrency = new Optional<string?>("EUR") });
        var tooLong = new CreateMarketRateCommandValidator().Validate(Rate() with { BaseCurrency = new Optional<string?>("EURO") });

        Assert.Equal(["base_currency", "quote_currency", "rate", "rate_date"], Fields(empty));
        Assert.Equal(["base_currency", "quote_currency", "rate", "tenor_days"], Fields(wrong));
        Assert.Equal(["quote_currency"], Fields(same));
        Assert.Equal(["base_currency"], Fields(tooLong));
    }

    [Fact]
    public void Import_IsAccepted_ForAFixing_AndRefused_ForAnUnknownSourceOrBadQuotes()
    {
        var ok = new ImportMarketRatesCommandValidator().Validate(Import("ecb", new Dictionary<string, decimal> { ["USD"] = 1.1m }));
        var empty = new ImportMarketRatesCommandValidator().Validate(new ImportMarketRatesCommand());
        var none = new ImportMarketRatesCommandValidator().Validate(Import("snb", new Dictionary<string, decimal>()));
        var bad = new ImportMarketRatesCommandValidator().Validate(Import("manual", new Dictionary<string, decimal> { ["US"] = 1m, ["GBP"] = 0m, ["JPY"] = 160m }));
        var many = new ImportMarketRatesCommandValidator().Validate(Import("ecb", Enumerable.Range(0, 61).ToDictionary(i => "A" + (char)('A' + (i / 26)) + (char)('A' + (i % 26)), _ => 1m)));

        Assert.True(ok.IsValid);
        Assert.Equal(["quotes", "rate_date", "source"], Fields(empty));
        Assert.Equal(["quotes"], Fields(none));
        Assert.Equal(["quotes.GBP", "quotes.US", "source"], Fields(bad));
        Assert.Equal(["quotes"], Fields(many));
    }

    [Fact]
    public void Mappings_AreRefused_WhenEmptyTooManyOrIncomplete()
    {
        var validator = new SaveAccountMappingsCommandValidator();
        var good = new AccountMappingInput { Role = new Optional<string?>("derivative_asset"), AccountId = new Optional<Guid?>(Guid.NewGuid()) };
        var bad = new AccountMappingInput { Role = new Optional<string?>("other") };

        var ok = validator.Validate(Mappings(good));
        var missing = validator.Validate(new SaveAccountMappingsCommand());
        var emptyList = validator.Validate(Mappings());
        var incomplete = validator.Validate(Mappings(bad, new AccountMappingInput()));
        var many = validator.Validate(Mappings([.. Enumerable.Repeat(good, 31)]));

        Assert.True(ok.IsValid);
        Assert.Equal(["mappings"], Fields(missing));
        Assert.Equal(["mappings"], Fields(emptyList));
        Assert.Equal(["mappings.0.account_id", "mappings.0.role", "mappings.1.account_id", "mappings.1.role"], Fields(incomplete));
        Assert.Equal(["mappings"], Fields(many));
    }

    [Fact]
    public void Contract_IsAccepted_WhenTheRequiredFieldsAreRight() =>
        Assert.True(new CreateContractCommandValidator().Validate(Contract()).IsValid);

    [Fact]
    public void Contract_IsRefused_WhenFieldsAreMissingOrWrong()
    {
        var validator = new CreateContractCommandValidator();
        var empty = validator.Validate(new CreateContractCommand());
        var wrong = validator.Validate(Contract() with
        {
            ContractCode = new Optional<string?>(new string('c', 41)),
            BankCounterpartyName = new Optional<string?>(new string('b', 161)),
            InstrumentType = new Optional<string?>("future"),
            HedgePurpose = new Optional<string?>("other"),
            BuyCurrency = new Optional<string?>("C"),
            SellCurrency = new Optional<string?>("CHF"),
            NotionalAmount = new Optional<decimal?>(0m),
            ForwardStrikeRate = new Optional<decimal?>(0m),
            SpotRateAtInception = new Optional<decimal?>(-1m),
            OptionCapRate = new Optional<decimal?>(0m),
            OptionFloorRate = new Optional<decimal?>(0m),
            ValueDate = new Optional<DateOnly?>(Day.AddDays(-1)),
            MaturityDate = new Optional<DateOnly?>(Day.AddDays(-2)),
            HedgedItemDescription = new Optional<string?>(new string('h', 256)),
            HedgeDocumentation = new Optional<string?>(new string('d', 5001)),
        });
        var same = validator.Validate(Contract() with { BuyCurrency = new Optional<string?>("CHF") });

        Assert.Equal(
            ["buy_currency", "hedge_purpose", "instrument_type", "maturity_date", "notional_amount", "sell_currency", "trade_date", "value_date"],
            Fields(empty));
        Assert.Equal(
            [
                "bank_counterparty_name", "buy_currency", "contract_code", "forward_strike_rate", "hedge_documentation", "hedge_purpose", "hedged_item_description",
                "instrument_type", "maturity_date", "notional_amount", "option_cap_rate", "option_floor_rate", "spot_rate_at_inception", "value_date",
            ],
            Fields(wrong));
        Assert.Equal(["sell_currency"], Fields(same));
    }

    [Fact]
    public void ContractChange_AcceptsAnEmptyBody_ButNotAFieldThatIsSentEmpty()
    {
        var validator = new UpdateContractCommandValidator();

        var empty = validator.Validate(new UpdateContractCommand());
        var blanked = validator.Validate(new UpdateContractCommand
        {
            InstrumentType = new Optional<string?>(value: null),
            NotionalAmount = new Optional<decimal?>(value: null),
            TradeDate = new Optional<DateOnly?>(value: null),
        });

        Assert.True(empty.IsValid);
        Assert.Equal(["instrument_type", "notional_amount", "trade_date"], Fields(blanked));
    }

    private static string[] Fields(ValidationResult result) => [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private static CreateMarketRateCommand Rate() => new()
    {
        RateDate = new Optional<DateOnly?>(Day),
        BaseCurrency = new Optional<string?>("EUR"),
        QuoteCurrency = new Optional<string?>("CHF"),
        Rate = new Optional<decimal?>(0.93m),
    };

    private static ImportMarketRatesCommand Import(string source, IReadOnlyDictionary<string, decimal> quotes) => new()
    {
        Source = new Optional<string?>(source),
        RateDate = new Optional<DateOnly?>(Day),
        Quotes = new Optional<IReadOnlyDictionary<string, decimal>?>(quotes),
    };

    private static SaveAccountMappingsCommand Mappings(params AccountMappingInput[] rows) => new() { Mappings = new Optional<IReadOnlyList<AccountMappingInput>?>(rows) };

    private static CreateContractCommand Contract() => new()
    {
        InstrumentType = new Optional<string?>(FxInstrumentTypes.ForwardOutright),
        HedgePurpose = new Optional<string?>(FxHedgePurposes.CashFlowHedge),
        BuyCurrency = new Optional<string?>("EUR"),
        SellCurrency = new Optional<string?>("CHF"),
        NotionalAmount = new Optional<decimal?>(1000m),
        TradeDate = new Optional<DateOnly?>(Day),
        ValueDate = new Optional<DateOnly?>(Day.AddDays(2)),
        MaturityDate = new Optional<DateOnly?>(Day.AddDays(30)),
    };
}
