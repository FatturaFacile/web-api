// <copyright file="FxOperationValidationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Allocations;
using FatturaFacile.Application.FxHedging.CashPools;
using FatturaFacile.Application.FxHedging.Compliance;
using FatturaFacile.Application.FxHedging.Exposure;
using FatturaFacile.Application.FxHedging.SafeHarbour;
using FatturaFacile.Application.FxHedging.Securities;
using FatturaFacile.Application.FxHedging.Sensitivity;
using FatturaFacile.Application.FxHedging.Settlement;
using FatturaFacile.Application.FxHedging.Valuations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.FxHedging;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.FxHedging;

/// <summary>The accepted and the refused requests of the allocation, valuation, settlement, safe harbour, securities, pool and report validators.</summary>
public sealed class FxOperationValidationTests
{
    private static readonly DateOnly Day = new(2030, 1, 10);

    [Fact]
    public void Allocation_IsAccepted_ForAnItemAndAPositiveAmount_AndRefused_OtherwiseOrWhenEmpty()
    {
        var validator = new AllocateContractCommandValidator();
        var ok = new AllocateContractCommand
        {
            ItemType = new Optional<string?>(FxCommercialItemTypes.CustomerInvoice),
            ItemId = new Optional<Guid?>(Guid.NewGuid()),
            AllocatedAmount = new Optional<decimal?>(0.01m),
        };

        Assert.True(validator.Validate(ok).IsValid);
        Assert.Equal(["allocated_amount", "item_id", "item_type"], Fields(validator.Validate(new AllocateContractCommand())));
        Assert.Equal(["allocated_amount", "item_type"], Fields(validator.Validate(ok with { AllocatedAmount = new Optional<decimal?>(0m), ItemType = new Optional<string?>("memo") })));
    }

    [Fact]
    public void Valuation_IsAccepted_WithoutADate_OrWithOne()
    {
        var validator = new ComputeMtmCommandValidator();

        Assert.True(validator.Validate(new ComputeMtmCommand()).IsValid);
        Assert.True(validator.Validate(new ComputeMtmCommand { ValuationDate = new Optional<DateOnly?>(Day), PostToLedger = new Optional<bool?>(true) }).IsValid);
    }

    [Fact]
    public void Settlement_IsAccepted_WithADate_AndRefused_WithoutOneOrWithANonPositiveFigure()
    {
        var validator = new SettleContractCommandValidator();
        var ok = new SettleContractCommand { SettlementDate = new Optional<DateOnly?>(Day) };

        Assert.True(validator.Validate(ok).IsValid);
        Assert.True(validator.Validate(ok with { Amount = new Optional<decimal?>(10m), SpotRate = new Optional<decimal?>(0.9m), AllocationId = new Optional<Guid?>(Guid.NewGuid()) }).IsValid);
        Assert.Equal(["settlement_date"], Fields(validator.Validate(new SettleContractCommand())));
        Assert.Equal(["amount", "spot_rate"], Fields(validator.Validate(ok with { Amount = new Optional<decimal?>(0m), SpotRate = new Optional<decimal?>(-1m) })));
    }

    [Fact]
    public void SafeHarbourRate_IsAccepted_ForBothDirections_AndRefused_WhenTheLimitOfTheDirectionIsMissing()
    {
        var validator = new StoreSafeHarbourRateCommandValidator();
        var advance = new StoreSafeHarbourRateCommand
        {
            FiscalYear = new Optional<int?>(2030),
            Currency = new Optional<string?>("EUR"),
            Direction = new Optional<string?>(FxSafeHarbourDirections.AdvanceToRelated),
            MinLendingRate = new Optional<decimal?>(1.5m),
        };
        var loan = advance with
        {
            Direction = new Optional<string?>(FxSafeHarbourDirections.LoanFromRelated),
            MinLendingRate = default,
            MaxBorrowingRate = new Optional<decimal?>(4m),
            Category = new Optional<string?>(FxFinancingCategories.Operational),
            CircularReference = new Optional<string?>("Circular 2030"),
            Notes = new Optional<string?>("Indicative"),
        };

        Assert.True(validator.Validate(advance).IsValid);
        Assert.True(validator.Validate(loan).IsValid);
        Assert.Equal(["currency", "direction", "fiscal_year"], Fields(validator.Validate(new StoreSafeHarbourRateCommand())));
        Assert.Equal(["min_lending_rate"], Fields(validator.Validate(advance with { MinLendingRate = default })));
        Assert.Equal(["max_borrowing_rate"], Fields(validator.Validate(loan with { MaxBorrowingRate = default })));
        Assert.Equal(
            ["category", "circular_reference", "fiscal_year", "max_borrowing_rate", "notes"],
            Fields(validator.Validate(loan with
            {
                FiscalYear = new Optional<int?>(1999),
                MaxBorrowingRate = new Optional<decimal?>(101m),
                Category = new Optional<string?>("other"),
                CircularReference = new Optional<string?>(new string('c', 161)),
                Notes = new Optional<string?>(new string('n', 256)),
            })));
    }

    [Fact]
    public void ComplianceReport_IsAccepted_WithoutAYear_OrWithAYearInRange_AndRefused_Otherwise()
    {
        var validator = new GetComplianceReportQueryValidator();

        Assert.True(validator.Validate(new GetComplianceReportQuery()).IsValid);
        Assert.True(validator.Validate(new GetComplianceReportQuery { Year = "2030", Jurisdiction = "CH" }).IsValid);
        Assert.Equal(["year"], Fields(validator.Validate(new GetComplianceReportQuery { Year = "next" })));
        Assert.Equal(["year"], Fields(validator.Validate(new GetComplianceReportQuery { Year = "1999" })));
        Assert.Equal(["year"], Fields(validator.Validate(new GetComplianceReportQuery { Year = "2101" })));
    }

    [Fact]
    public void Sensitivity_IsAccepted_WithShocksInRange_AndRefused_Otherwise()
    {
        var validator = new GetSensitivityQueryValidator();

        Assert.True(validator.Validate(new GetSensitivityQuery { Shocks = new Dictionary<string, string> { ["USD"] = "5", ["GBP"] = "-90", ["JPY"] = "300" } }).IsValid);
        Assert.True(validator.Validate(new GetSensitivityQuery { AsOf = "2030-01-01", HorizonMonths = "6", Shocks = new Dictionary<string, string> { ["USD"] = "0.5" } }).IsValid);
        Assert.Equal(["shocks"], Fields(validator.Validate(new GetSensitivityQuery())));
        Assert.Equal(["shocks"], Fields(validator.Validate(new GetSensitivityQuery { Shocks = Enumerable.Range(0, 13).ToDictionary(i => "C" + i.ToString(System.Globalization.CultureInfo.InvariantCulture), _ => "1") })));
        Assert.Equal(
            ["horizon_months", "shocks.AUD", "shocks.CHF", "shocks.GBP", "shocks.JPY"],
            Fields(validator.Validate(new GetSensitivityQuery
            {
                HorizonMonths = "0",
                Shocks = new Dictionary<string, string> { ["JPY"] = " ", ["CHF"] = "lots", ["GBP"] = "-91", ["AUD"] = "301" },
            })));
    }

    [Fact]
    public void Exposure_IsAccepted_WithValidCurrenciesAndPeriod_AndRefused_Otherwise()
    {
        var validator = new GetExposureQueryValidator();

        Assert.True(validator.Validate(new GetExposureQuery()).IsValid);
        Assert.True(validator.Validate(new GetExposureQuery { AsOf = "2030-01-01", HorizonMonths = "24", Currencies = ["USD", "GBP"] }).IsValid);
        Assert.Equal(["as_of", "currencies.0", "horizon_months"], Fields(validator.Validate(new GetExposureQuery { AsOf = "x", HorizonMonths = "99", Currencies = ["U"] })));
        Assert.Equal(["currencies"], Fields(validator.Validate(new GetExposureQuery { Currencies = [.. Enumerable.Repeat("USD", 13)] })));
    }

    [Fact]
    public void SecuritiesOverview_NeedsAValidDay_WhenOneIsSent()
    {
        var validator = new GetSecuritiesOverviewQueryValidator();

        Assert.True(validator.Validate(new GetSecuritiesOverviewQuery()).IsValid);
        Assert.True(validator.Validate(new GetSecuritiesOverviewQuery { AsOf = "2030-12-31" }).IsValid);
        Assert.Equal(["as_of"], Fields(validator.Validate(new GetSecuritiesOverviewQuery { AsOf = "year end" })));
    }

    [Fact]
    public void Movement_IsAccepted_WithTheFiguresOfItsType_AndRefused_WhenTheyAreMissing()
    {
        var validator = new RecordTransactionCommandValidator();

        Assert.True(validator.Validate(Movement(FxSecurityTransactionTypes.Buy) with { Quantity = new Optional<decimal?>(10m), Price = new Optional<decimal?>(99.5m), Fees = new Optional<decimal?>(1m) }).IsValid);
        Assert.True(validator.Validate(Movement(FxSecurityTransactionTypes.CouponReceipt) with { Amount = new Optional<decimal?>(5m), AccruedInterest = new Optional<decimal?>(0m), WithholdingTax = new Optional<decimal?>(1m), Notes = new Optional<string?>("Q1") }).IsValid);
        Assert.True(validator.Validate(Movement(FxSecurityTransactionTypes.YearEndValuation) with { Price = new Optional<decimal?>(0m) }).IsValid);
        Assert.True(validator.Validate(Movement(FxSecurityTransactionTypes.MaturityRedemption)).IsValid);
        Assert.Equal(["quantity"], Fields(validator.Validate(Movement(FxSecurityTransactionTypes.Sell) with { Price = new Optional<decimal?>(1m) })));
        Assert.Equal(["price", "quantity"], Fields(validator.Validate(Movement(FxSecurityTransactionTypes.Buy))));
        Assert.Equal(["amount"], Fields(validator.Validate(Movement(FxSecurityTransactionTypes.CouponReceipt))));
        Assert.Equal(["price"], Fields(validator.Validate(Movement(FxSecurityTransactionTypes.YearEndValuation))));
        Assert.Equal(["trade_date", "transaction_type"], Fields(validator.Validate(new RecordTransactionCommand())));
        Assert.Equal(
            ["accrued_interest", "fees", "notes", "withholding_tax"],
            Fields(validator.Validate(Movement(FxSecurityTransactionTypes.MaturityRedemption) with
            {
                Fees = new Optional<decimal?>(-1m),
                AccruedInterest = new Optional<decimal?>(-1m),
                WithholdingTax = new Optional<decimal?>(-1m),
                Notes = new Optional<string?>(new string('n', 256)),
            })));
    }

    [Fact]
    public void Holding_IsAccepted_ForANewAndAChangedPosition_AndRefused_WhenTheFieldsAreWrong()
    {
        var create = new CreateHoldingCommandValidator();
        var update = new UpdateHoldingCommandValidator();
        var ok = new CreateHoldingCommand
        {
            IsinCode = new Optional<string?>("CH0038863350"),
            SecurityName = new Optional<string?>("Nestle time deposit"),
            Currency = new Optional<string?>("EUR"),
            AssetClass = new Optional<string?>(FxAssetClasses.TimeDeposit),
            CouponRate = new Optional<decimal?>(3.65m),
            CouponFrequency = new Optional<string?>("at_maturity"),
            PurchaseDate = new Optional<DateOnly?>(Day),
            MaturityDate = new Optional<DateOnly?>(Day.AddYears(1)),
        };

        Assert.True(create.Validate(ok).IsValid);
        Assert.True(update.Validate(new UpdateHoldingCommand()).IsValid);
        Assert.True(update.Validate(new UpdateHoldingCommand { SecurityName = new Optional<string?>("Renamed"), IssuerName = new Optional<string?>("Issuer") }).IsValid);
        Assert.Equal(["asset_class", "currency", "isin_code", "security_name"], Fields(create.Validate(new CreateHoldingCommand())));
        Assert.Equal(["isin_code", "security_name"], Fields(update.Validate(new UpdateHoldingCommand { IsinCode = new Optional<string?>("SHORT"), SecurityName = new Optional<string?>(null) })));
        Assert.Equal(
            ["asset_class", "coupon_frequency", "coupon_rate", "currency", "issuer_name", "maturity_date"],
            Fields(create.Validate(ok with
            {
                AssetClass = new Optional<string?>("crypto"),
                CouponFrequency = new Optional<string?>("hourly"),
                CouponRate = new Optional<decimal?>(101m),
                Currency = new Optional<string?>("EURO"),
                IssuerName = new Optional<string?>(new string('i', 161)),
                MaturityDate = new Optional<DateOnly?>(Day.AddDays(-1)),
            })));
    }

    [Fact]
    public void Pool_IsAccepted_ForANewAndAChangedStructure_AndRefused_WhenTheFieldsAreWrong()
    {
        var create = new CreateCashPoolCommandValidator();
        var update = new UpdateCashPoolCommandValidator();
        var rule = new RateRuleInput { ReferenceRatePercent = new Optional<decimal?>(2m), SpreadBps = new Optional<int?>(50) };
        var ok = new CreateCashPoolCommand
        {
            PoolName = new Optional<string?>("Group pool"),
            GroupHoldingCompanyId = new Optional<Guid?>(Guid.NewGuid()),
            Currency = new Optional<string?>("EUR"),
            HeaderMasterAccountId = new Optional<Guid?>(Guid.NewGuid()),
            PoolingType = new Optional<string?>(FxPoolingTypes.TargetBalancing),
            TargetBalanceAmount = new Optional<decimal?>(1_000m),
            DayCountConvention = new Optional<string?>(FxDayCountConventions.Act365),
            SafeHarbourEnforcement = new Optional<string?>(FxSafeHarbourEnforcements.Block),
            IntercompanyLendingRateRule = new Optional<RateRuleInput?>(rule),
            IntercompanyBorrowingRateRule = new Optional<RateRuleInput?>(rule with { FloorPercent = new Optional<decimal?>(0.5m), ReferenceRate = new Optional<string?>("EURIBOR") }),
        };

        Assert.True(create.Validate(ok).IsValid);
        Assert.True(update.Validate(new UpdateCashPoolCommand()).IsValid);
        Assert.True(update.Validate(new UpdateCashPoolCommand { PoolName = new Optional<string?>("Renamed"), IntercompanyLendingRateRule = new Optional<RateRuleInput?>(rule) }).IsValid);
        Assert.Equal(
            ["currency", "group_holding_company_id", "header_master_account_id", "intercompany_borrowing_rate_rule", "intercompany_lending_rate_rule", "pool_name", "pooling_type"],
            Fields(create.Validate(new CreateCashPoolCommand())));
        Assert.Equal(["pool_name"], Fields(update.Validate(new UpdateCashPoolCommand { PoolName = new Optional<string?>(null) })));
        Assert.Equal(["target_balance_amount"], Fields(create.Validate(ok with { TargetBalanceAmount = default })));
    }

    private static string[] Fields(ValidationResult result) => [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private static RecordTransactionCommand Movement(string type) => new()
    {
        TransactionType = new Optional<string?>(type),
        TradeDate = new Optional<DateOnly?>(Day),
    };
}
