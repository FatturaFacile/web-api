// <copyright file="FxHedgingWiringTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application;
using FatturaFacile.Application.FxHedging;
using FatturaFacile.Application.FxHedging.AccountMappings;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Application.FxHedging.Contracts;
using FatturaFacile.Application.FxHedging.MarketRates;
using FatturaFacile.Application.FxHedging.Options;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Domain.FxHedging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.FxHedging;

/// <summary>The mapping, the registration, the defaults and the options of the FX hedging module.</summary>
public sealed class FxHedgingWiringTests
{
    [Fact]
    public void MappingProfile_IsValid() =>
        new MapperConfiguration(cfg => cfg.AddProfile<FxHedgingMappingProfile>(), NullLoggerFactory.Instance).AssertConfigurationIsValid();

    [Fact]
    public void MappingProfile_ComputesTheAllocatedShareAndTheRemainingNotional()
    {
        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<FxHedgingMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();

        var partly = mapper.Map<ContractDto>(new FxDerivativeContract { NotionalAmount = 3000m, AllocatedNotional = 1000m, SettledNotional = 500m });
        var empty = mapper.Map<ContractDto>(new FxDerivativeContract());
        var rate = mapper.Map<MarketRateDto>(new FxMarketRate { BaseCurrency = "EUR", Rate = 0.93m });

        Assert.Equal((33.33m, 2500m), (partly.AllocatedPercentage, partly.RemainingNotional));
        Assert.Equal((0m, 0m), (empty.AllocatedPercentage, empty.RemainingNotional));
        Assert.Equal(("EUR", 0.93m, null), (rate.BaseCurrency, rate.Rate, rate.TenantId));
    }

    [Fact]
    public void AddFxHedging_RegistersTheScopedServices()
    {
        var services = new ServiceCollection();

        Assert.Same(services, services.AddFxHedging());

        foreach (var type in new[] { typeof(FxTenantProfile), typeof(FxRateBook), typeof(FxMarketRateStore), typeof(AccountMappingReader), typeof(ContractWriter) })
        {
            Assert.Contains(services, d => d.ServiceType == type && d.Lifetime == ServiceLifetime.Scoped);
        }

        Assert.Throws<ArgumentNullException>(() => FxHedgingRegistration.AddFxHedging(null!));
        Assert.Contains("FatturaFacile.Application.FxHedging", ApplicationLayerRegistration.RegisteredNamespaces);
    }

    [Fact]
    public async Task Options_ListTheEnumerationsAndTheDefaults()
    {
        var options = await new GetFxOptionsQueryHandler().Handle(new GetFxOptionsQuery(), CancellationToken.None);

        Assert.Equal(["fx_forward_outright", "fx_swap", "fx_option_collar"], options.InstrumentTypes);
        Assert.Equal(["cash_flow_hedge", "fair_value_hedge", "speculative_non_hedge"], options.HedgePurposes);
        Assert.Equal(["draft", "active", "partially_allocated", "settled", "expired", "cancelled"], options.ContractStatuses);
        Assert.Equal(["customer_invoice", "supplier_invoice", "sales_order", "purchase_order"], options.CommercialItemTypes);
        Assert.Equal(["open", "settled", "cancelled"], options.AllocationStatuses);
        Assert.Equal(["ecb", "snb", "manual", "seed"], options.RateSources);
        Assert.Equal(["valuation", "settlement", "recycling"], options.EntryEvents);
        Assert.Equal(["proposed", "posted"], options.EntryStatuses);
        Assert.Equal(14, options.AccountRoles.Count);
        Assert.Equal(["CHF", "EUR", "USD", "GBP"], options.Currencies);
        Assert.Equal([-5m, -1m, 1m, 5m], options.SensitivityPresets);
        Assert.Equal((60m, 100m), (options.HedgePolicy.MinRatio, options.HedgePolicy.MaxRatio));
        Assert.Equal((80m, 125m), (options.EffectivenessCorridor.Low, options.EffectivenessCorridor.High));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new GetFxOptionsQueryHandler().Handle(null!, CancellationToken.None));
    }

    [Theory]
    [InlineData("chf", 0.50)]
    [InlineData("EUR", 2.00)]
    [InlineData("usd", 4.00)]
    [InlineData("GBP", 4.00)]
    [InlineData("JPY", 0.00)]
    public void InterestRate_IsTheMoneyMarketRateOfTheCurrency(string currency, double expected)
    {
        Assert.Equal(Math.Round((decimal)expected, 8, MidpointRounding.ToEven), FxHedgingDefaults.InterestRate(currency));
        Assert.Throws<ArgumentNullException>(() => FxHedgingDefaults.InterestRate(null!));
    }

    [Fact]
    public void Format_RoundsHalvesAwayFromZero()
    {
        Assert.Equal(2.35m, FxFormat.Money(2.345m));
        Assert.Equal(-2.35m, FxFormat.Money(-2.345m));
        Assert.Equal(0.12345679m, FxFormat.Rate(0.123456785m));
    }

    [Fact]
    public void Lists_CoverEveryValue()
    {
        Assert.Equal(["ecb", "snb"], FxRateSources.Importable);
        Assert.Contains(FxHedgingDefaults.Switzerland, FxHedgingDefaults.Jurisdictions);
        Assert.Contains(FxHedgingDefaults.Italy, FxHedgingDefaults.Jurisdictions);
        Assert.Contains("deferred_hedge_result", FxAccountRoles.All);
    }

    [Fact]
    public void Errors_CarryAStableCodeAndTheirParameters()
    {
        Assert.Equal("fx_hedging_unsupported_jurisdiction", FxHedgingErrors.UnsupportedJurisdiction("FR").Code);
        Assert.Equal("FR", FxHedgingErrors.UnsupportedJurisdiction("FR").Parameters["jurisdiction"]);
        Assert.Equal("fx_hedging_contract_code_taken", FxHedgingErrors.ContractCodeTaken("X").Code);
        Assert.Equal("X", FxHedgingErrors.ContractCodeTaken("X").Parameters["code"]);
        Assert.Equal("fx_hedging_account_not_found", FxHedgingErrors.AccountNotFound("derivative_asset").Code);
        Assert.Equal("active", FxHedgingErrors.ContractNotCancellable("active").Parameters["status"]);
        Assert.Equal("fx_hedging_tenant_missing", FxHedgingErrors.TenantMissing().Code);
        Assert.Equal("fx_hedging_rate_source_not_importable", FxHedgingErrors.RateSourceNotImportable().Code);
        Assert.Equal("fx_hedging_contract_has_settlements", FxHedgingErrors.ContractHasSettlements().Code);
        Assert.Equal("fx_hedging_hedge_documentation_required", FxHedgingErrors.HedgeDocumentationRequired().Code);
        Assert.Equal("fx_hedging_contract_not_draft", FxHedgingErrors.ContractNotDraft("active").Code);
        Assert.Equal("fx_hedging_contract_not_editable", FxHedgingErrors.ContractNotEditable("active").Code);
        Assert.Equal("fx_hedging_contract_not_expirable", FxHedgingErrors.ContractNotExpirable("draft").Code);
        Assert.Equal("fx_hedging_company_not_found", FxHedgingErrors.CompanyNotFound().Code);
        Assert.Equal("fx_hedging_rate_not_found", FxHedgingErrors.RateNotFound().Code);
        Assert.Equal("fx_hedging_contract_not_found", FxHedgingErrors.ContractNotFound().Code);
        Assert.Equal("fx_hedging_rate_same_currency", FxHedgingErrors.RateSameCurrency().Code);
        Assert.Equal("fx_hedging_rate_not_positive", FxHedgingErrors.RateNotPositive().Code);
    }
}
