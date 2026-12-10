// <copyright file="RecurringContractsPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Billing;
using FatturaFacile.Application.RecurringContracts.Contracts;
using FatturaFacile.Application.RecurringContracts.Indexation;
using FatturaFacile.Application.RecurringContracts.Lifecycle;
using FatturaFacile.Application.RecurringContracts.PriceIndices;
using FluentValidation;

namespace FatturaFacile.Api.RecurringContracts;

/// <summary>
/// Reads the JSON bodies of the recurring contracts, reporting values of the wrong type with the validation errors.
/// </summary>
public static class RecurringContractsPayload
{
    /// <summary>Reads a new contract.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateRecurringContractCommand> CreateAsync(JsonElement body, IValidator<CreateRecurringContractCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = WithFields(reader, body, new CreateRecurringContractCommand());
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a contract.</summary>
    /// <param name="id">The contract.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateRecurringContractCommand> UpdateAsync(Guid id, JsonElement body, IValidator<UpdateRecurringContractCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = WithFields(reader, body, new UpdateRecurringContractCommand(id));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a price index rate.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpsertPriceIndexRateCommand> RateAsync(JsonElement body, IValidator<UpsertPriceIndexRateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpsertPriceIndexRateCommand
        {
            IndexType = reader.ReadString(body, "index_type"),
            Period = reader.ReadString(body, "period"),
            IndexValue = reader.ReadDecimal(body, "index_value"),
            PublishedAt = reader.ReadDateOnly(body, "published_at"),
            SourceReference = reader.ReadString(body, "source_reference"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the cancellation of a contract.</summary>
    /// <param name="id">The contract.</param>
    /// <param name="body">The body, which may be empty.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CancelRecurringContractCommand> CancelAsync(Guid id, JsonElement body, IValidator<CancelRecurringContractCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CancelRecurringContractCommand(id) { CancellationReason = reader.ReadString(body, "cancellation_reason") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the renewal of a contract.</summary>
    /// <param name="id">The contract.</param>
    /// <param name="body">The body, which may be empty.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RenewRecurringContractCommand> RenewAsync(Guid id, JsonElement body, IValidator<RenewRecurringContractCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RenewRecurringContractCommand(id) { RenewalMonths = reader.ReadInt(body, "renewal_months") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the indexation of a contract.</summary>
    /// <param name="id">The contract.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ApplyContractIndexationCommand> IndexationAsync(Guid id, JsonElement body, IValidator<ApplyContractIndexationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ApplyContractIndexationCommand(id) { PriceIndexRateId = reader.ReadGuid(body, "price_index_rate_id") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a manual billing run.</summary>
    /// <param name="body">The body, which may be empty.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RunBillingCommand> RunAsync(JsonElement body, IValidator<RunBillingCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RunBillingCommand
        {
            CutoffDate = reader.ReadDateOnly(body, "cutoff_date"),
            ContractIds = reader.ReadStringList(body, "contract_ids"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static T WithFields<T>(JsonFieldReader reader, JsonElement body, T command)
        where T : RecurringContractFields =>
        command with
        {
            CustomerId = reader.ReadGuid(body, "customer_id"),
            ContractNumber = reader.ReadString(body, "contract_number"),
            Title = reader.ReadString(body, "title"),
            ContractType = reader.ReadString(body, "contract_type"),
            Status = reader.ReadString(body, "status"),
            StartDate = reader.ReadDateOnly(body, "start_date"),
            EndDate = reader.ReadDateOnly(body, "end_date"),
            BillingFrequency = reader.ReadString(body, "billing_frequency"),
            CustomIntervalDays = reader.ReadInt(body, "custom_interval_days"),
            BillingTiming = reader.ReadString(body, "billing_timing"),
            NextBillingDate = reader.ReadDateOnly(body, "next_billing_date"),
            AutoRenew = reader.ReadBoolean(body, "auto_renew"),
            RenewalPeriodMonths = reader.ReadInt(body, "renewal_period_months"),
            NoticePeriodDays = reader.ReadInt(body, "notice_period_days"),
            Currency = reader.ReadString(body, "currency"),
            PaymentTermId = reader.ReadGuid(body, "payment_term_id"),
            PaymentMethod = reader.ReadString(body, "payment_method"),
            InvoiceAutoIssue = reader.ReadBoolean(body, "invoice_auto_issue"),
            Notes = reader.ReadString(body, "notes"),
            Lines = reader.ReadArray(body, "lines").Select((line, index) => ReadLine(reader, line, index)),
            IndexationClause = ReadClause(reader, body),
        };

    private static Optional<IndexationClauseInput?> ReadClause(JsonFieldReader reader, JsonElement body)
    {
        var raw = reader.ReadStructure(body, "indexation_clause");
        if (!raw.HasValue)
        {
            return default;
        }

        if (raw.Value is not { } element)
        {
            return new Optional<IndexationClauseInput?>(value: null);
        }

        const string key = "indexation_clause.";
        return new Optional<IndexationClauseInput?>(new IndexationClauseInput(
            reader.ReadString(element, "index_type", key + "index_type"),
            reader.ReadDecimal(element, "base_index_value", key + "base_index_value"),
            reader.ReadString(element, "base_index_period", key + "base_index_period"),
            reader.ReadInt(element, "adjustment_frequency_months", key + "adjustment_frequency_months"),
            reader.ReadDecimal(element, "pass_through_percent", key + "pass_through_percent"),
            reader.ReadDecimal(element, "floor_percent", key + "floor_percent"),
            reader.ReadDecimal(element, "cap_percent", key + "cap_percent"),
            reader.ReadDateOnly(element, "next_adjustment_date", key + "next_adjustment_date")));
    }

    private static RecurringContractLineInput ReadLine(JsonFieldReader reader, JsonElement line, int index)
    {
        var key = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
        return new RecurringContractLineInput(
            reader.ReadGuid(line, "product_id", key + "product_id"),
            reader.ReadString(line, "description", key + "description"),
            reader.ReadDecimal(line, "quantity", key + "quantity"),
            reader.ReadDecimal(line, "unit_price", key + "unit_price"),
            reader.ReadDecimal(line, "discount_percent", key + "discount_percent"),
            reader.ReadGuid(line, "vat_rate_id", key + "vat_rate_id"),
            reader.ReadDecimal(line, "tax_rate", key + "tax_rate"),
            reader.ReadString(line, "proration_mode", key + "proration_mode"),
            reader.ReadInt(line, "sort_order", key + "sort_order"));
    }
}
