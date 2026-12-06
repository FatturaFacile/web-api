// <copyright file="AccrualPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.Accruals;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// Reads the requests of the accruals and deferrals (Laravel "AccrualController" inline rules): the JSON bodies of the store, the
/// preview, the year-end closing and the reversals, and the query strings of the list, the summary and the reconciliation export. JSON
/// type mistakes are kept for the validation step.
/// </summary>
public static class AccrualPayload
{
    /// <summary>
    /// Reads the body of a store request and validates it.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateAccrualCommand> ReadStoreAsync(JsonElement body, IValidator<CreateAccrualCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateAccrualCommand
        {
            AccrualType = reader.ReadString(body, "accrual_type").Value,
            Description = reader.ReadString(body, "description").Value,
            TotalAmount = reader.ReadDecimal(body, "total_amount").Value,
            CoverageStart = reader.ReadDateOnly(body, "coverage_start").Value,
            CoverageEnd = reader.ReadDateOnly(body, "coverage_end").Value,
            CutoffDate = reader.ReadDateOnly(body, "cutoff_date").Value,
            IncomeStatementAccountId = reader.ReadGuid(body, "income_statement_account_id").Value,
            BalanceSheetAccountId = reader.ReadGuid(body, "balance_sheet_account_id").Value,
            CostCenterId = reader.ReadGuid(body, "cost_center_id").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>
    /// Reads the body of a preview request and validates it.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<PreviewAccrualQuery> ReadPreviewAsync(JsonElement body, IValidator<PreviewAccrualQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new PreviewAccrualQuery
        {
            TotalAmount = reader.ReadDecimal(body, "total_amount").Value,
            CompetenceStartDate = reader.ReadDateOnly(body, "competence_start_date").Value,
            CompetenceEndDate = reader.ReadDateOnly(body, "competence_end_date").Value,
            Direction = reader.ReadString(body, "direction").Value,
            AccrualType = reader.ReadString(body, "accrual_type").Value,
            DocumentDate = reader.ReadDateOnly(body, "document_date").Value,
            FiscalYearId = reader.ReadGuid(body, "fiscal_year_id").Value,
            Year = reader.ReadInt(body, "year").Value,
            CutoffDate = reader.ReadDateOnly(body, "cutoff_date").Value,
        };
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>
    /// Reads the body of a year-end closing request and validates it.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<GenerateAccrualClosingEntriesCommand> ReadClosingAsync(JsonElement body, IValidator<GenerateAccrualClosingEntriesCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new GenerateAccrualClosingEntriesCommand
        {
            FiscalYearId = reader.ReadGuid(body, "fiscal_year_id").Value,
            Year = reader.ReadInt(body, "year").Value,
            ItemKeys = ReadItemKeys(reader, body),
            BalanceSheetAccounts = ReadBalanceSheetAccounts(reader, body),
            AutoGenerateReversals = reader.ReadBoolean(body, "auto_generate_reversals").Value ?? false,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>
    /// Reads the body of a reversals request and validates it.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<GenerateAccrualReversalsCommand> ReadReversalsAsync(JsonElement body, IValidator<GenerateAccrualReversalsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new GenerateAccrualReversalsCommand
        {
            FiscalYearId = reader.ReadGuid(body, "fiscal_year_id").Value,
            Year = reader.ReadInt(body, "year").Value,
            AccrualIds = ReadAccrualIds(reader, body),
            ReversalDate = reader.ReadDateOnly(body, "reversal_date").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>
    /// Reads the filters shared by the summary and the reconciliation export.
    /// </summary>
    /// <param name="reader">The query reader.</param>
    /// <param name="filters">Receives the filter values.</param>
    public static void ReadFilters(LedgerQueryReader reader, out AccrualSummaryFilters filters)
    {
        ArgumentNullException.ThrowIfNull(reader);
        filters = new AccrualSummaryFilters
        {
            FiscalYearId = reader.ReadGuid("fiscal_year_id"),
            Year = reader.ReadInt("year"),
            AccrualType = reader.ReadString("accrual_type"),
            AccountId = reader.ReadGuid("account_id"),
            SourceType = reader.ReadString("source_type"),
            Status = reader.ReadString("status"),
            CompetenceFrom = reader.ReadDate("competence_from"),
            CompetenceTo = reader.ReadDate("competence_to"),
            Search = reader.ReadString("search"),
        };
    }

    /// <summary>
    /// Reads the query string of the summary.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The summary query.</returns>
    public static GetAccrualSummaryQuery ReadSummary(IQueryCollection query)
    {
        var reader = new LedgerQueryReader(query);
        ReadFilters(reader, out var f);
        reader.ThrowIfInvalid();
        return new GetAccrualSummaryQuery
        {
            FiscalYearId = f.FiscalYearId,
            Year = f.Year,
            AccrualType = f.AccrualType,
            AccountId = f.AccountId,
            SourceType = f.SourceType,
            Status = f.Status,
            CompetenceFrom = f.CompetenceFrom,
            CompetenceTo = f.CompetenceTo,
            Search = f.Search,
        };
    }

    /// <summary>
    /// Reads the query string of the reconciliation export.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The export query.</returns>
    public static ExportAccrualReconciliationQuery ReadExport(IQueryCollection query)
    {
        var reader = new LedgerQueryReader(query);
        ReadFilters(reader, out var f);
        var format = reader.ReadString("format");
        reader.ThrowIfInvalid();
        return new ExportAccrualReconciliationQuery
        {
            FiscalYearId = f.FiscalYearId,
            Year = f.Year,
            AccrualType = f.AccrualType,
            AccountId = f.AccountId,
            SourceType = f.SourceType,
            Status = f.Status,
            CompetenceFrom = f.CompetenceFrom,
            CompetenceTo = f.CompetenceTo,
            Search = f.Search,
            Format = format,
        };
    }

    private static IReadOnlyList<AccrualItemKey>? ReadItemKeys(JsonFieldReader reader, JsonElement body)
    {
        var array = reader.ReadArray(body, "item_keys");
        if (array.Value is not { } elements)
        {
            return null;
        }

        var keys = new List<AccrualItemKey>(elements.Count);
        for (var index = 0; index < elements.Count; index++)
        {
            var prefix = "item_keys." + index.ToString(CultureInfo.InvariantCulture) + ".";
            var element = elements[index];
            var type = reader.ReadString(element, "source_type", prefix + "source_type").Value;
            var line = reader.ReadGuid(element, "source_line_id", prefix + "source_line_id").Value;
            keys.Add(new AccrualItemKey(type, line));
        }

        return keys;
    }

    private static IReadOnlyDictionary<string, Guid?>? ReadBalanceSheetAccounts(JsonFieldReader reader, JsonElement body)
    {
        var map = reader.ReadObject(body, "balance_sheet_accounts");
        if (map.Value is not { } entries)
        {
            return null;
        }

        var element = JsonSerializer.SerializeToElement(entries);
        var accounts = new Dictionary<string, Guid?>(StringComparer.Ordinal);
        foreach (var type in entries.Keys)
        {
            var account = reader.ReadGuid(element, type, "balance_sheet_accounts." + type);
            if (account.HasValue)
            {
                accounts[type] = account.Value;
            }
        }

        return accounts;
    }

    private static IReadOnlyList<Guid>? ReadAccrualIds(JsonFieldReader reader, JsonElement body)
    {
        var array = reader.ReadArray(body, "accrual_ids");
        if (array.Value is not { } elements)
        {
            return null;
        }

        var ids = new List<Guid>(elements.Count);
        for (var index = 0; index < elements.Count; index++)
        {
            var wrapper = JsonSerializer.SerializeToElement(new Dictionary<string, JsonElement>(StringComparer.Ordinal) { ["value"] = elements[index] });
            var id = reader.ReadGuid(wrapper, "value", "accrual_ids." + index.ToString(CultureInfo.InvariantCulture)).Value;
            if (id is { } parsed)
            {
                ids.Add(parsed);
            }
        }

        return ids;
    }
}
