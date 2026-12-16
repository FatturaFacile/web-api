// <copyright file="ControllingPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Controlling.CostCenters;
using FatturaFacile.Application.Controlling.Jobs;
using FatturaFacile.Application.Controlling.Kpis;
using FatturaFacile.Application.Controlling.Ledger;
using FluentValidation;

namespace FatturaFacile.Api.Controlling;

/// <summary>Reads the JSON bodies and the query strings of the controlling forms, reporting values of the wrong type with the validation errors.</summary>
public static class ControllingPayload
{
    /// <summary>Reads a new cost center.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateCostCenterCommand> CostCenterAsync(JsonElement body, IValidator<CreateCostCenterCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateCostCenterCommand
        {
            ParentId = reader.ReadGuid(body, "parent_id"),
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            CenterType = reader.ReadString(body, "center_type"),
            ResponsibleUserId = reader.ReadGuid(body, "responsible_user_id"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a cost center.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateCostCenterCommand> CostCenterChangeAsync(Guid id, JsonElement body, IValidator<UpdateCostCenterCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateCostCenterCommand
        {
            Id = id,
            ParentId = reader.ReadGuid(body, "parent_id"),
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            CenterType = reader.ReadString(body, "center_type"),
            ResponsibleUserId = reader.ReadGuid(body, "responsible_user_id"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new job.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateJobCommand> JobAsync(JsonElement body, IValidator<CreateJobCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateJobCommand
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            CustomerId = reader.ReadGuid(body, "customer_id"),
            SalesOrderId = reader.ReadGuid(body, "sales_order_id"),
            CostCenterId = reader.ReadGuid(body, "cost_center_id"),
            Status = reader.ReadString(body, "status"),
            StartDate = reader.ReadDateOnly(body, "start_date"),
            EndDate = reader.ReadDateOnly(body, "end_date"),
            ContractValue = reader.ReadDecimal(body, "contract_value"),
            EstimatedCostBudget = reader.ReadDecimal(body, "estimated_cost_budget"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a job.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateJobCommand> JobChangeAsync(Guid id, JsonElement body, IValidator<UpdateJobCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateJobCommand
        {
            Id = id,
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            CustomerId = reader.ReadGuid(body, "customer_id"),
            SalesOrderId = reader.ReadGuid(body, "sales_order_id"),
            CostCenterId = reader.ReadGuid(body, "cost_center_id"),
            Status = reader.ReadString(body, "status"),
            StartDate = reader.ReadDateOnly(body, "start_date"),
            EndDate = reader.ReadDateOnly(body, "end_date"),
            ContractValue = reader.ReadDecimal(body, "contract_value"),
            EstimatedCostBudget = reader.ReadDecimal(body, "estimated_cost_budget"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a manual analytical adjustment.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateLedgerEntryCommand> LedgerEntryAsync(JsonElement body, IValidator<CreateLedgerEntryCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateLedgerEntryCommand
        {
            PostingDate = reader.ReadDateOnly(body, "posting_date"),
            AccountCode = reader.ReadString(body, "account_code"),
            NatureType = reader.ReadString(body, "nature_type"),
            CostCenterId = reader.ReadGuid(body, "cost_center_id"),
            JobId = reader.ReadGuid(body, "job_id"),
            ProductId = reader.ReadGuid(body, "product_id"),
            ProductFamilyId = reader.ReadGuid(body, "product_family_id"),
            CustomerId = reader.ReadGuid(body, "customer_id"),
            SalesAgentId = reader.ReadGuid(body, "sales_agent_id"),
            Amount = reader.ReadDecimal(body, "amount"),
            Quantity = reader.ReadDecimal(body, "quantity"),
            Description = reader.ReadString(body, "description"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a financial snapshot.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateFinancialSnapshotCommand> SnapshotAsync(JsonElement body, IValidator<CreateFinancialSnapshotCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateFinancialSnapshotCommand
        {
            SnapshotDate = reader.ReadDateOnly(body, "snapshot_date"),
            Mode = reader.ReadString(body, "mode"),
            AccountsReceivableBalance = reader.ReadDecimal(body, "accounts_receivable_balance"),
            OverdueReceivablesBalance = reader.ReadDecimal(body, "overdue_receivables_balance"),
            AccountsPayableBalance = reader.ReadDecimal(body, "accounts_payable_balance"),
            InventoryValuationBalance = reader.ReadDecimal(body, "inventory_valuation_balance"),
            CashAndBankBalance = reader.ReadDecimal(body, "cash_and_bank_balance"),
            CreditSalesPeriod = reader.ReadDecimal(body, "credit_sales_period"),
            CreditPurchasesPeriod = reader.ReadDecimal(body, "credit_purchases_period"),
            CogsPeriod = reader.ReadDecimal(body, "cogs_period"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the filters of the analytical ledger.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The filters; an absent or blank filter is null.</returns>
    public static LedgerEntryFilter LedgerFilter(IQueryCollection query) => new()
    {
        DateFrom = Value(query, "date_from"),
        DateTo = Value(query, "date_to"),
        FiscalYear = Value(query, "fiscal_year"),
        FiscalMonth = Value(query, "fiscal_month"),
        CostCenterId = Value(query, "cost_center_id"),
        JobId = Value(query, "job_id"),
        NatureType = Value(query, "nature_type"),
        SourceType = Value(query, "source_type"),
        AllocationRunId = Value(query, "allocation_run_id"),
    };

    /// <summary>Reads one value of the query string.</summary>
    /// <param name="query">The query string.</param>
    /// <param name="name">The name of the value.</param>
    /// <returns>The value, or null when it is absent or blank.</returns>
    public static string? Value(IQueryCollection query, string name)
    {
        ArgumentNullException.ThrowIfNull(query);
        return query.TryGetValue(name, out var values) && !string.IsNullOrWhiteSpace(values.ToString()) ? values.ToString() : null;
    }
}
