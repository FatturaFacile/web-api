// <copyright file="FxHedgingPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.FxHedging.AccountMappings;
using FatturaFacile.Application.FxHedging.Allocations;
using FatturaFacile.Application.FxHedging.CashPools;
using FatturaFacile.Application.FxHedging.Compliance;
using FatturaFacile.Application.FxHedging.Contracts;
using FatturaFacile.Application.FxHedging.Exposure;
using FatturaFacile.Application.FxHedging.MarketRates;
using FatturaFacile.Application.FxHedging.Pooling;
using FatturaFacile.Application.FxHedging.SafeHarbour;
using FatturaFacile.Application.FxHedging.Securities;
using FatturaFacile.Application.FxHedging.Sensitivity;
using FatturaFacile.Application.FxHedging.Settlement;
using FatturaFacile.Application.FxHedging.Valuations;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.FxHedging;

/// <summary>Reads the JSON bodies and the query strings of the FX hedging endpoints, reporting values of the wrong type with the validation errors.</summary>
public static class FxHedgingPayload
{
    /// <summary>Reads the filters of the list of market rates.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The filters.</returns>
    public static MarketRateFilters RateFilter(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new MarketRateFilters
        {
            BaseCurrency = Text(query, "base_currency"),
            QuoteCurrency = Text(query, "quote_currency"),
            Source = Text(query, "source"),
            Date = Text(query, "date"),
            TenorDays = Text(query, "tenor_days"),
        };
    }

    /// <summary>Reads the filters of the list of contracts.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The filters.</returns>
    public static ContractFilters ContractFilter(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new ContractFilters
        {
            Status = Text(query, "status"),
            InstrumentType = Text(query, "instrument_type"),
            HedgePurpose = Text(query, "hedge_purpose"),
            BuyCurrency = Text(query, "buy_currency"),
            SellCurrency = Text(query, "sell_currency"),
            MaturityFrom = Text(query, "maturity_from"),
            MaturityTo = Text(query, "maturity_to"),
        };
    }

    /// <summary>Reads a manual market rate.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateMarketRateCommand> RateAsync(JsonElement body, IValidator<CreateMarketRateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateMarketRateCommand
        {
            RateDate = reader.ReadDateOnly(body, "rate_date"),
            BaseCurrency = reader.ReadString(body, "base_currency"),
            QuoteCurrency = reader.ReadString(body, "quote_currency"),
            Rate = reader.ReadDecimal(body, "rate"),
            TenorDays = reader.ReadInt(body, "tenor_days"),
            SwapPoints = reader.ReadDecimal(body, "swap_points"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the daily fixing to import.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<ImportMarketRatesCommand> ImportAsync(JsonElement body, IValidator<ImportMarketRatesCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ImportMarketRatesCommand
        {
            Source = reader.ReadString(body, "source"),
            RateDate = reader.ReadDateOnly(body, "rate_date"),
            Quotes = reader.ReadDecimalMap(body, "quotes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the account mappings to save.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<SaveAccountMappingsCommand> MappingsAsync(JsonElement body, IValidator<SaveAccountMappingsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveAccountMappingsCommand { Mappings = Mappings(reader, body) };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new contract.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateContractCommand> ContractAsync(JsonElement body, IValidator<CreateContractCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateContractCommand
        {
            ContractCode = reader.ReadString(body, "contract_code"),
            CompanyId = reader.ReadGuid(body, "company_id"),
            BankCounterpartyId = reader.ReadGuid(body, "bank_counterparty_id"),
            BankCounterpartyName = reader.ReadString(body, "bank_counterparty_name"),
            InstrumentType = reader.ReadString(body, "instrument_type"),
            HedgePurpose = reader.ReadString(body, "hedge_purpose"),
            BuyCurrency = reader.ReadString(body, "buy_currency"),
            SellCurrency = reader.ReadString(body, "sell_currency"),
            NotionalAmount = reader.ReadDecimal(body, "notional_amount"),
            ForwardStrikeRate = reader.ReadDecimal(body, "forward_strike_rate"),
            SpotRateAtInception = reader.ReadDecimal(body, "spot_rate_at_inception"),
            SwapPoints = reader.ReadDecimal(body, "swap_points"),
            OptionCapRate = reader.ReadDecimal(body, "option_cap_rate"),
            OptionFloorRate = reader.ReadDecimal(body, "option_floor_rate"),
            TradeDate = reader.ReadDateOnly(body, "trade_date"),
            ValueDate = reader.ReadDateOnly(body, "value_date"),
            MaturityDate = reader.ReadDateOnly(body, "maturity_date"),
            HedgedItemDescription = reader.ReadString(body, "hedged_item_description"),
            HedgeDocumentation = reader.ReadString(body, "hedge_documentation"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a contract.</summary>
    /// <param name="id">The contract.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateContractCommand> ContractChangeAsync(Guid id, JsonElement body, IValidator<UpdateContractCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateContractCommand
        {
            Id = id,
            ContractCode = reader.ReadString(body, "contract_code"),
            CompanyId = reader.ReadGuid(body, "company_id"),
            BankCounterpartyId = reader.ReadGuid(body, "bank_counterparty_id"),
            BankCounterpartyName = reader.ReadString(body, "bank_counterparty_name"),
            InstrumentType = reader.ReadString(body, "instrument_type"),
            HedgePurpose = reader.ReadString(body, "hedge_purpose"),
            BuyCurrency = reader.ReadString(body, "buy_currency"),
            SellCurrency = reader.ReadString(body, "sell_currency"),
            NotionalAmount = reader.ReadDecimal(body, "notional_amount"),
            ForwardStrikeRate = reader.ReadDecimal(body, "forward_strike_rate"),
            SpotRateAtInception = reader.ReadDecimal(body, "spot_rate_at_inception"),
            SwapPoints = reader.ReadDecimal(body, "swap_points"),
            OptionCapRate = reader.ReadDecimal(body, "option_cap_rate"),
            OptionFloorRate = reader.ReadDecimal(body, "option_floor_rate"),
            TradeDate = reader.ReadDateOnly(body, "trade_date"),
            ValueDate = reader.ReadDateOnly(body, "value_date"),
            MaturityDate = reader.ReadDateOnly(body, "maturity_date"),
            HedgedItemDescription = reader.ReadString(body, "hedged_item_description"),
            HedgeDocumentation = reader.ReadString(body, "hedge_documentation"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the filters of the list of safe harbour rates.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The filters.</returns>
    public static SafeHarbourRateFilters SafeHarbourFilter(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new SafeHarbourRateFilters { FiscalYear = Text(query, "fiscal_year"), Currency = Text(query, "currency") };
    }

    /// <summary>Reads the filters of the compliance audit trail.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The filters.</returns>
    public static FindingFilters FindingFilter(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new FindingFilters { SubjectType = Text(query, "subject_type"), SubjectId = Text(query, "subject_id"), Status = Text(query, "status") };
    }

    /// <summary>Reads the parameters of the exposure report.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static GetExposureQuery ExposureQuery(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        var currencies = query
            .Where(p => string.Equals(p.Key, "currencies", StringComparison.Ordinal) || IsIndexed(p.Key, "currencies"))
            .SelectMany(p => p.Value.OfType<string>())
            .ToList();
        return new GetExposureQuery { AsOf = Text(query, "as_of"), HorizonMonths = Text(query, "horizon_months"), Currencies = currencies };
    }

    /// <summary>Reads the parameters of the sensitivity simulation; the shocks are sent as "shocks[EUR]=5".</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static GetSensitivityQuery SensitivityQuery(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        var shocks = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var parameter in query.Where(p => IsIndexed(p.Key, "shocks") && p.Key.Length > "shocks[]".Length))
        {
            shocks[parameter.Key["shocks[".Length..^1].ToUpperInvariant()] = parameter.Value.ToString();
        }

        return new GetSensitivityQuery { AsOf = Text(query, "as_of"), HorizonMonths = Text(query, "horizon_months"), Shocks = shocks };
    }

    /// <summary>Reads the parameters of the compliance report.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static GetComplianceReportQuery ReportQuery(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new GetComplianceReportQuery { Year = Text(query, "year"), Jurisdiction = Text(query, "jurisdiction") };
    }

    /// <summary>Reads the allocation of a contract.</summary>
    /// <param name="contractId">The contract.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<AllocateContractCommand> AllocationAsync(Guid contractId, JsonElement body, IValidator<AllocateContractCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AllocateContractCommand
        {
            ContractId = contractId,
            ItemType = reader.ReadString(body, "item_type"),
            ItemId = reader.ReadGuid(body, "item_id"),
            AllocatedAmount = reader.ReadDecimal(body, "allocated_amount"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the valuation of a contract.</summary>
    /// <param name="contractId">The contract.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<ComputeMtmCommand> MtmAsync(Guid contractId, JsonElement body, IValidator<ComputeMtmCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ComputeMtmCommand
        {
            ContractId = contractId,
            ValuationDate = reader.ReadDateOnly(body, "valuation_date"),
            PostToLedger = reader.ReadBoolean(body, "post_to_ledger"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the settlement of a contract.</summary>
    /// <param name="contractId">The contract.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<SettleContractCommand> SettlementAsync(Guid contractId, JsonElement body, IValidator<SettleContractCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SettleContractCommand
        {
            ContractId = contractId,
            SettlementDate = reader.ReadDateOnly(body, "settlement_date"),
            AllocationId = reader.ReadGuid(body, "allocation_id"),
            Amount = reader.ReadDecimal(body, "amount"),
            SpotRate = reader.ReadDecimal(body, "spot_rate"),
            PostToLedger = reader.ReadBoolean(body, "post_to_ledger"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a safe harbour rate.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<StoreSafeHarbourRateCommand> SafeHarbourAsync(JsonElement body, IValidator<StoreSafeHarbourRateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new StoreSafeHarbourRateCommand
        {
            FiscalYear = reader.ReadInt(body, "fiscal_year"),
            Currency = reader.ReadString(body, "currency"),
            Direction = reader.ReadString(body, "direction"),
            Category = reader.ReadString(body, "category"),
            MinLendingRate = reader.ReadDecimal(body, "min_lending_rate"),
            MaxBorrowingRate = reader.ReadDecimal(body, "max_borrowing_rate"),
            CircularReference = reader.ReadString(body, "circular_reference"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the filters of the list of securities positions.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The filters.</returns>
    public static HoldingFilters HoldingFilter(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new HoldingFilters
        {
            AssetClass = Text(query, "asset_class"),
            Status = Text(query, "status"),
            Currency = Text(query, "currency"),
            Search = Text(query, "search"),
        };
    }

    /// <summary>Reads the parameters of the securities overview.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static GetSecuritiesOverviewQuery OverviewQuery(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new GetSecuritiesOverviewQuery { AsOf = Text(query, "as_of") };
    }

    /// <summary>Reads the filters of the list of cash pools.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The filters.</returns>
    public static CashPoolFilters PoolFilter(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new CashPoolFilters { Status = Text(query, "status"), PoolingType = Text(query, "pooling_type") };
    }

    /// <summary>Reads a new securities position.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateHoldingCommand> HoldingAsync(JsonElement body, IValidator<CreateHoldingCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateHoldingCommand
        {
            CompanyId = reader.ReadGuid(body, "company_id"),
            CustodyBankAccountId = reader.ReadGuid(body, "custody_bank_account_id"),
            IsinCode = reader.ReadString(body, "isin_code"),
            SecurityName = reader.ReadString(body, "security_name"),
            IssuerName = reader.ReadString(body, "issuer_name"),
            Currency = reader.ReadString(body, "currency"),
            AssetClass = reader.ReadString(body, "asset_class"),
            CouponRate = reader.ReadDecimal(body, "coupon_rate"),
            CouponFrequency = reader.ReadString(body, "coupon_frequency"),
            PurchaseDate = reader.ReadDateOnly(body, "purchase_date"),
            MaturityDate = reader.ReadDateOnly(body, "maturity_date"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a securities position.</summary>
    /// <param name="id">The position.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateHoldingCommand> HoldingChangeAsync(Guid id, JsonElement body, IValidator<UpdateHoldingCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateHoldingCommand
        {
            Id = id,
            CompanyId = reader.ReadGuid(body, "company_id"),
            CustodyBankAccountId = reader.ReadGuid(body, "custody_bank_account_id"),
            IsinCode = reader.ReadString(body, "isin_code"),
            SecurityName = reader.ReadString(body, "security_name"),
            IssuerName = reader.ReadString(body, "issuer_name"),
            Currency = reader.ReadString(body, "currency"),
            AssetClass = reader.ReadString(body, "asset_class"),
            CouponRate = reader.ReadDecimal(body, "coupon_rate"),
            CouponFrequency = reader.ReadString(body, "coupon_frequency"),
            PurchaseDate = reader.ReadDateOnly(body, "purchase_date"),
            MaturityDate = reader.ReadDateOnly(body, "maturity_date"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a movement of the securities ledger.</summary>
    /// <param name="holdingId">The position.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<RecordTransactionCommand> TransactionAsync(Guid holdingId, JsonElement body, IValidator<RecordTransactionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordTransactionCommand
        {
            HoldingId = holdingId,
            TransactionType = reader.ReadString(body, "transaction_type"),
            TradeDate = reader.ReadDateOnly(body, "trade_date"),
            Quantity = reader.ReadDecimal(body, "quantity"),
            Price = reader.ReadDecimal(body, "price"),
            Amount = reader.ReadDecimal(body, "amount"),
            Fees = reader.ReadDecimal(body, "fees"),
            AccruedInterest = reader.ReadDecimal(body, "accrued_interest"),
            WithholdingTax = reader.ReadDecimal(body, "withholding_tax"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the batch revaluation of the portfolio.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<RevaluePortfolioCommand> RevalueAsync(JsonElement body, IValidator<RevaluePortfolioCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RevaluePortfolioCommand
        {
            AsOf = reader.ReadDateOnly(body, "as_of"),
            RecordYearEnd = reader.ReadBoolean(body, "record_year_end"),
            Prices = reader.ReadDecimalMap(body, "prices"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new cash pool.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateCashPoolCommand> PoolAsync(JsonElement body, IValidator<CreateCashPoolCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateCashPoolCommand
        {
            PoolCode = reader.ReadString(body, "pool_code"),
            PoolName = reader.ReadString(body, "pool_name"),
            GroupHoldingCompanyId = reader.ReadGuid(body, "group_holding_company_id"),
            Currency = reader.ReadString(body, "currency"),
            HeaderMasterAccountId = reader.ReadGuid(body, "header_master_account_id"),
            PoolingType = reader.ReadString(body, "pooling_type"),
            TargetBalanceAmount = reader.ReadDecimal(body, "target_balance_amount"),
            DayCountConvention = reader.ReadString(body, "day_count_convention"),
            QuarterLiquidationSchedule = reader.ReadStructure(body, "quarter_liquidation_schedule"),
            SafeHarbourEnforcement = reader.ReadString(body, "safe_harbour_enforcement"),
            IntercompanyLendingRateRule = Rule(reader, body, "intercompany_lending_rate_rule"),
            IntercompanyBorrowingRateRule = Rule(reader, body, "intercompany_borrowing_rate_rule"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a cash pool.</summary>
    /// <param name="id">The pool.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateCashPoolCommand> PoolChangeAsync(Guid id, JsonElement body, IValidator<UpdateCashPoolCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateCashPoolCommand
        {
            Id = id,
            PoolCode = reader.ReadString(body, "pool_code"),
            PoolName = reader.ReadString(body, "pool_name"),
            GroupHoldingCompanyId = reader.ReadGuid(body, "group_holding_company_id"),
            Currency = reader.ReadString(body, "currency"),
            HeaderMasterAccountId = reader.ReadGuid(body, "header_master_account_id"),
            PoolingType = reader.ReadString(body, "pooling_type"),
            TargetBalanceAmount = reader.ReadDecimal(body, "target_balance_amount"),
            DayCountConvention = reader.ReadString(body, "day_count_convention"),
            QuarterLiquidationSchedule = reader.ReadStructure(body, "quarter_liquidation_schedule"),
            SafeHarbourEnforcement = reader.ReadString(body, "safe_harbour_enforcement"),
            IntercompanyLendingRateRule = Rule(reader, body, "intercompany_lending_rate_rule"),
            IntercompanyBorrowingRateRule = Rule(reader, body, "intercompany_borrowing_rate_rule"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the parameters of the tree of a pool.</summary>
    /// <param name="poolId">The pool.</param>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static GetCashPoolTreeQuery TreeQuery(Guid poolId, IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new GetCashPoolTreeQuery(poolId, Text(query, "as_of"));
    }

    /// <summary>Reads the parameters of the scalar statement of a pool.</summary>
    /// <param name="poolId">The pool.</param>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static GetScalarStatementQuery StatementQuery(Guid poolId, IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new GetScalarStatementQuery { PoolId = poolId, From = Text(query, "from"), To = Text(query, "to"), ParticipantId = Text(query, "participant_id") };
    }

    /// <summary>Reads the day filter of the sweep journal.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The day as sent, or <see langword="null"/>.</returns>
    public static string? SweepDay(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return Text(query, "date");
    }

    /// <summary>Reads a participant to add to a pool.</summary>
    /// <param name="poolId">The pool.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<AddParticipantCommand> ParticipantAsync(Guid poolId, JsonElement body, IValidator<AddParticipantCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AddParticipantCommand
        {
            PoolId = poolId,
            SubsidiaryCompanyId = reader.ReadGuid(body, "subsidiary_company_id"),
            SubsidiaryBankAccountId = reader.ReadGuid(body, "subsidiary_bank_account_id"),
            IntercompanyCurrentAccountId = reader.ReadGuid(body, "intercompany_current_account_id"),
            Jurisdiction = reader.ReadString(body, "jurisdiction"),
            TargetFloor = reader.ReadDecimal(body, "target_floor"),
            TargetCeiling = reader.ReadDecimal(body, "target_ceiling"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a participant.</summary>
    /// <param name="poolId">The pool.</param>
    /// <param name="participantId">The participant.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateParticipantCommand> ParticipantChangeAsync(Guid poolId, Guid participantId, JsonElement body, IValidator<UpdateParticipantCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateParticipantCommand
        {
            PoolId = poolId,
            ParticipantId = participantId,
            SubsidiaryCompanyId = reader.ReadGuid(body, "subsidiary_company_id"),
            SubsidiaryBankAccountId = reader.ReadGuid(body, "subsidiary_bank_account_id"),
            IntercompanyCurrentAccountId = reader.ReadGuid(body, "intercompany_current_account_id"),
            Jurisdiction = reader.ReadString(body, "jurisdiction"),
            TargetFloor = reader.ReadDecimal(body, "target_floor"),
            TargetCeiling = reader.ReadDecimal(body, "target_ceiling"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the daily sweep to run.</summary>
    /// <param name="poolId">The pool.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<RunSweepCommand> SweepAsync(Guid poolId, JsonElement body, IValidator<RunSweepCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RunSweepCommand
        {
            PoolId = poolId,
            SweepDate = reader.ReadDateOnly(body, "sweep_date"),
            Simulate = reader.ReadBoolean(body, "simulate"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the quarterly liquidation to run.</summary>
    /// <param name="poolId">The pool.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<RunLiquidationCommand> LiquidationAsync(Guid poolId, JsonElement body, IValidator<RunLiquidationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RunLiquidationCommand
        {
            PoolId = poolId,
            Year = reader.ReadInt(body, "year"),
            Quarter = reader.ReadInt(body, "quarter"),
            Simulate = reader.ReadBoolean(body, "simulate"),
            BlockOnBreach = reader.ReadBoolean(body, "block_on_breach"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static Optional<RateRuleInput?> Rule(JsonFieldReader reader, JsonElement body, string name)
    {
        var raw = reader.ReadStructure(body, name);
        if (!raw.HasValue)
        {
            return default;
        }

        if (raw.Value is not { } element)
        {
            return new Optional<RateRuleInput?>(value: null);
        }

        // A list is not a rule: it has no field, which the validator reports as a missing rule.
        return new Optional<RateRuleInput?>(element.ValueKind != JsonValueKind.Object
            ? new RateRuleInput()
            : new RateRuleInput
            {
                ReferenceRate = reader.ReadString(element, "reference_rate", name + ".reference_rate"),
                ReferenceRatePercent = reader.ReadDecimal(element, "reference_rate_percent", name + ".reference_rate_percent"),
                SpreadBps = reader.ReadInt(element, "spread_bps", name + ".spread_bps"),
                FloorPercent = reader.ReadDecimal(element, "floor_percent", name + ".floor_percent"),
            });
    }

    private static bool IsIndexed(string key, string name) => key.StartsWith(name + "[", StringComparison.Ordinal) && key.EndsWith(']', StringComparison.Ordinal);

    private static string? Text(IQueryCollection query, string name) =>
        query.TryGetValue(name, out var values) && values.Count > 0 && !string.IsNullOrEmpty(values[0]) ? values[0] : null;

    private static Optional<IReadOnlyList<AccountMappingInput>?> Mappings(JsonFieldReader reader, JsonElement body)
    {
        var raw = reader.ReadArray(body, "mappings");
        if (!raw.HasValue)
        {
            return default;
        }

        IReadOnlyList<AccountMappingInput>? rows = raw.Value?.Select((item, index) => Mapping(reader, item, index)).ToList();
        return new Optional<IReadOnlyList<AccountMappingInput>?>(rows);
    }

    private static AccountMappingInput Mapping(JsonFieldReader reader, JsonElement item, int index)
    {
        var prefix = "mappings." + index.ToString(CultureInfo.InvariantCulture) + ".";
        return new AccountMappingInput
        {
            Role = reader.ReadString(item, "role", prefix + "role"),
            AccountId = reader.ReadGuid(item, "account_id", prefix + "account_id"),
        };
    }
}
