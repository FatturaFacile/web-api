// <copyright file="MigrationDryRunService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Frozen;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.DataMigration;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Checks every staged row against the rules and the stored data. It writes no business record.</summary>
/// <param name="rows">The staged rows.</param>
/// <param name="errors">The problems.</param>
/// <param name="accounts">The ledger accounts.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="products">The products.</param>
/// <param name="employees">The employees.</param>
/// <param name="invoices">The sales invoices.</param>
/// <param name="periods">The fiscal periods.</param>
/// <param name="tenant">The tenant.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "One repository per checked table.")]
public sealed class MigrationDryRunService(
    IRepository<MigrationStagingRow> rows,
    IRepository<MigrationValidationError> errors,
    IRepository<LedgerAccount> accounts,
    IRepository<Contact> contacts,
    IRepository<CatalogProduct> products,
    IRepository<Employee> employees,
    IRepository<Invoice> invoices,
    FiscalPeriodResolver periods,
    ITenantProvider tenant,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>Validates a job and stores the outcome on it.</summary>
    /// <param name="job">The tracked job.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The summary.</returns>
    public Task<MigrationDryRunSummary> RunAsync(MigrationJob job, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(job);
        return RunCoreAsync(job, cancellationToken);
    }

    private static string Upper(string value) => value.Trim().ToUpperInvariant();

    private static MigrationValidationError Error(MigrationJob job, MigrationStagingRow row, MigrationIssue issue) => new()
    {
        MigrationJobId = job.Id,
        RowIndex = row.RowIndex,
        SourceRecordIdentifier = row.SourceRecordIdentifier,
        EntityType = row.EntityType,
        FieldName = issue.Field,
        RawValue = issue.Value.Length > 500 ? issue.Value[..500] : issue.Value,
        ErrorCode = issue.Code,
        SuggestedFix = issue.SuggestedFix is { Length: > 200 } fix ? fix[..200] : issue.SuggestedFix,
    };

    private async Task<MigrationDryRunSummary> RunCoreAsync(MigrationJob job, CancellationToken cancellationToken)
    {
        var jobId = job.Id;
        foreach (var old in await errors.ListAsync(e => e.MigrationJobId == jobId, cancellationToken).ConfigureAwait(false))
        {
            errors.Remove(old);
        }

        var metadata = MigrationJson.Read<MigrationMetadata>(job.MetadataJson);
        var staged = (await rows.ListAsync(r => r.MigrationJobId == jobId, cancellationToken).ConfigureAwait(false)).OrderBy(r => r.RowIndex).ToList();
        var checkedRows = staged.ConvertAll(row => (Row: row, Result: MigrationRowChecker.Check(
            row.EntityType,
            MigrationJson.Read<Dictionary<string, string>>(row.RawJson),
            metadata.MappingsByEntity.TryGetValue(row.EntityType, out var mapping) ? mapping : FrozenDictionary<string, MigrationColumnMapping>.Empty,
            metadata.ValueTransformations)));

        var fiscal = 0;
        foreach (var (_, result) in checkedRows)
        {
            fiscal += result.Issues.Count(i => i.Code.StartsWith("INVALID_I", StringComparison.Ordinal) || i.Code.StartsWith("INVALID_S", StringComparison.Ordinal));
        }

        var referential = await CheckReferencesAsync(checkedRows, cancellationToken).ConfigureAwait(false);
        var balance = await CheckBalanceAsync(checkedRows, cancellationToken).ConfigureAwait(false);

        var errorRows = 0;
        var errorCount = 0;
        foreach (var (row, result) in checkedRows)
        {
            errorRows += result.Issues.Count > 0 ? 1 : 0;
            errorCount += result.Issues.Count;
            foreach (var issue in result.Issues)
            {
                await errors.AddAsync(Error(job, row, issue), cancellationToken).ConfigureAwait(false);
            }

            row.MappedJson = MigrationJson.Serialize(result.Values);
            row.IsValid = result.Issues.Count == 0;
            rows.Update(row);
        }

        var passed = staged.Count > 0 && errorRows == 0 && balance.IsBalanced;
        var summary = new MigrationDryRunSummary(
            staged.Count,
            staged.Count - errorRows,
            errorRows,
            errorCount,
            staged.GroupBy(r => r.EntityType, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal),
            fiscal,
            referential,
            balance,
            passed);

        job.DryRunPassed = passed;
        job.TotalRows = staged.Count;
        job.ErrorRows = errorRows;
        job.DryRunSummaryJson = MigrationJson.Serialize(summary);
        job.DryRunAt = clock.UtcNow;
        job.Status = passed ? MigrationJobStatuses.DryRunValidated : MigrationJobStatuses.Mapped;
        job.Version++;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return summary;
    }

    private async Task<MigrationGlBalance> CheckBalanceAsync(List<(MigrationStagingRow Row, MigrationRowResult Result)> checkedRows, CancellationToken cancellationToken)
    {
        var opening = checkedRows.Where(c => string.Equals(c.Row.EntityType, MigrationEntities.OpeningGlBalances, StringComparison.Ordinal)).ToList();
        if (opening.Count == 0)
        {
            return new MigrationGlBalance(HasOpeningBalances: false, 0m, 0m, 0m, IsBalanced: true);
        }

        decimal Total(string field) => opening.Sum(c => decimal.TryParse(c.Result.Values.GetValueOrDefault(field), NumberStyles.Number, CultureInfo.InvariantCulture, out var n) ? n : 0m);
        var debit = Total("debit_amount");
        var credit = Total("credit_amount");
        var first = opening[0].Result;
        if (debit != credit)
        {
            first.Issues.Add(new MigrationIssue("credit_amount", credit.ToString(CultureInfo.InvariantCulture), "UNBALANCED_OPENING_GL_BALANCES", debit.ToString(CultureInfo.InvariantCulture)));
        }

        // The journal is dated by its first row and needs an open period.
        if (DateOnly.TryParseExact(first.Values.GetValueOrDefault("entry_date"), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            try
            {
                _ = await periods.ForDateAsync(date, cancellationToken).ConfigureAwait(false);
            }
            catch (RequestValidationException)
            {
                first.Issues.Add(new MigrationIssue("entry_date", first.Values["entry_date"], "NO_OPEN_FISCAL_PERIOD"));
            }
        }

        return new MigrationGlBalance(HasOpeningBalances: true, debit, credit, debit - credit, debit == credit);
    }

    private async Task<int> CheckReferencesAsync(List<(MigrationStagingRow Row, MigrationRowResult Result)> checkedRows, CancellationToken cancellationToken)
    {
        var present = checkedRows.Select(c => c.Row.EntityType).ToHashSet(StringComparer.Ordinal);
        var tenantId = tenant.TenantId;
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var failed = 0;

        var accountCodes = new HashSet<string>(StringComparer.Ordinal);
        if (present.Contains(MigrationEntities.ChartOfAccounts) || present.Contains(MigrationEntities.OpeningGlBalances))
        {
            accountCodes.UnionWith((await accounts.ListAsync(a => a.TenantId == tenantId, cancellationToken).ConfigureAwait(false)).Select(a => Upper(a.AccountCode)));
        }

        var taxIds = new HashSet<string>(StringComparer.Ordinal);
        if (present.Contains(MigrationEntities.Customers) || present.Contains(MigrationEntities.Vendors))
        {
            foreach (var contact in await contacts.ListAsync(c => c.VatNumber != null || c.UidNumber != null, cancellationToken).ConfigureAwait(false))
            {
                _ = contact.VatNumber is { } vat && taxIds.Add(Upper(vat));
                _ = contact.UidNumber is { } uid && taxIds.Add(Upper(uid));
            }
        }

        var storedCatalogProduct = present.Contains(MigrationEntities.Products)
            ? await products.ListAsync(p => p.TenantId == tenantId, cancellationToken).ConfigureAwait(false)
            : Array.Empty<CatalogProduct>();
        var skus = storedCatalogProduct.Select(p => Upper(p.Sku)).ToHashSet(StringComparer.Ordinal);
        var storedEmployee = present.Contains(MigrationEntities.Employees)
            ? await employees.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)
            : Array.Empty<Employee>();
        var emails = storedEmployee.Select(e => Upper(e.WorkEmail)).ToHashSet(StringComparer.Ordinal);
        var storedInvoice = present.Contains(MigrationEntities.HistoricalInvoices)
            ? await invoices.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)
            : Array.Empty<Invoice>();
        var numbers = storedInvoice.Select(i => Upper(i.InvoiceNumber)).ToHashSet(StringComparer.Ordinal);

        var stagedCodes = checkedRows
            .Where(c => string.Equals(c.Row.EntityType, MigrationEntities.ChartOfAccounts, StringComparison.Ordinal))
            .Select(c => Upper(c.Result.Values.GetValueOrDefault("code") ?? string.Empty))
            .ToHashSet(StringComparer.Ordinal);

        foreach (var (row, result) in checkedRows)
        {
            string Value(string field) => Upper(result.Values.GetValueOrDefault(field) ?? string.Empty);
            void Duplicate(string field, ISet<string> stored)
            {
                var value = Value(field);
                if (value.Length > 0 && (stored.Contains(value) || !seen.Add($"{row.EntityType}|{field}|{value}")))
                {
                    result.Issues.Add(new MigrationIssue(field, result.Values[field], "DUPLICATE_RECORD_KEY"));
                    failed++;
                }
            }

            void Known(string field)
            {
                var value = Value(field);
                if (value.Length > 0 && !accountCodes.Contains(value) && !stagedCodes.Contains(value))
                {
                    result.Issues.Add(new MigrationIssue(field, result.Values[field], "UNKNOWN_ACCOUNT_CODE"));
                    failed++;
                }
            }

            if (string.Equals(row.EntityType, MigrationEntities.ChartOfAccounts, StringComparison.Ordinal))
            {
                Duplicate("code", accountCodes);
                Known("parent_code");
            }
            else if (string.Equals(row.EntityType, MigrationEntities.Customers, StringComparison.Ordinal) || string.Equals(row.EntityType, MigrationEntities.Vendors, StringComparison.Ordinal))
            {
                Duplicate("vat_number", taxIds);
                Duplicate("uid_number", taxIds);
            }
            else if (string.Equals(row.EntityType, MigrationEntities.Products, StringComparison.Ordinal))
            {
                Duplicate("sku", skus);
            }
            else if (string.Equals(row.EntityType, MigrationEntities.Employees, StringComparison.Ordinal))
            {
                Duplicate("email", emails);
            }
            else if (string.Equals(row.EntityType, MigrationEntities.OpeningGlBalances, StringComparison.Ordinal))
            {
                Known("account_code");
            }
            else if (string.Equals(result.Values.GetValueOrDefault("direction"), "active", StringComparison.Ordinal))
            {
                Duplicate("invoice_number", numbers);
            }
        }

        return failed;
    }
}
