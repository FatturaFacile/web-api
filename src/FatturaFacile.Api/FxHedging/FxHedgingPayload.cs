// <copyright file="FxHedgingPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.FxHedging.AccountMappings;
using FatturaFacile.Application.FxHedging.Allocations;
using FatturaFacile.Application.FxHedging.Compliance;
using FatturaFacile.Application.FxHedging.Contracts;
using FatturaFacile.Application.FxHedging.Exposure;
using FatturaFacile.Application.FxHedging.MarketRates;
using FatturaFacile.Application.FxHedging.SafeHarbour;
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
