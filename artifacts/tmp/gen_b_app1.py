import os

root = r"C:/Users/david/source/repos/forks/forkB/FatturaFacile.Application/Sales/Receivables/Items"
os.makedirs(root, exist_ok=True)


def gen(name, body):
    header = '// <copyright file="{0}.cs" company="Fattura Facile">\n// Copyright (c) Fattura Facile. All rights reserved.\n// </copyright>\n\n'.format(name)
    with open(os.path.join(root, name + ".cs"), "w", encoding="utf-8", newline="\n") as handle:
        handle.write(header + body.strip("\n") + "\n")


gen("ReceivablesFilter", """
namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// The raw query-string filters of the receivables endpoints (Laravel "ReceivablesQueryRequest"). Dates, booleans and enums
/// are kept as text so the validator can report them on the snake_case field names.
/// </summary>
/// <param name="CustomerId">The customer; <see cref="Guid.Empty"/> when the value is not a UUID.</param>
/// <param name="DocumentType">The document type (invoice or debit_note).</param>
/// <param name="Currency">The ISO currency code.</param>
/// <param name="Status">The receivable status.</param>
public sealed record ReceivablesFilter(Guid? CustomerId = null, string? DocumentType = null, string? Currency = null, string? Status = null)
{
    /// <summary>
    /// Gets the aging bucket key.
    /// </summary>
    public string? Bucket { get; init; }

    /// <summary>
    /// Gets the open-only flag as text.
    /// </summary>
    public string? OpenOnly { get; init; }

    /// <summary>
    /// Gets the lower bound of the due date.
    /// </summary>
    public string? DueFrom { get; init; }

    /// <summary>
    /// Gets the upper bound of the due date.
    /// </summary>
    public string? DueTo { get; init; }

    /// <summary>
    /// Gets the lower bound of the issue date.
    /// </summary>
    public string? IssuedFrom { get; init; }

    /// <summary>
    /// Gets the upper bound of the issue date.
    /// </summary>
    public string? IssuedTo { get; init; }

    /// <summary>
    /// Gets the lower bound of the value date.
    /// </summary>
    public string? ValueFrom { get; init; }

    /// <summary>
    /// Gets the upper bound of the value date.
    /// </summary>
    public string? ValueTo { get; init; }

    /// <summary>
    /// Gets the start of the period (ledger and statement).
    /// </summary>
    public string? From { get; init; }

    /// <summary>
    /// Gets the end of the period (ledger and statement).
    /// </summary>
    public string? To { get; init; }
}
""")

gen("ReceivablesFilterParser", """
using System.Globalization;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Reads the raw text of <see cref="ReceivablesFilter"/> once the validator accepted it.
/// </summary>
public static class ReceivablesFilterParser
{
    /// <summary>
    /// Parses a day.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <returns>The day; <see langword="null"/> when the text is empty or not a date.</returns>
    public static DateOnly? Day(string? value) =>
        DateOnly.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;

    /// <summary>
    /// Parses a boolean written as 1, 0, true or false.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <returns>The flag; <see langword="null"/> when the text is not a boolean.</returns>
    public static bool? Flag(string? value) => value?.Trim().ToLowerInvariant() switch
    {
        "1" or "true" => true,
        "0" or "false" => false,
        _ => null,
    };

    /// <summary>
    /// Trims a text and turns a blank into <see langword="null"/>.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <returns>The trimmed text.</returns>
    public static string? Text(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
""")

gen("ReceivablesFilterValidator{T}", """
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// The base of the query validators that carry <see cref="ReceivablesFilter"/>: the rules of Laravel "ReceivablesQueryRequest".
/// </summary>
/// <typeparam name="T">The validated query.</typeparam>
public abstract class ReceivablesFilterValidator<T> : AbstractValidator<T>
{
    private static readonly string[] DocumentTypes = ["invoice", "debit_note"];
    private static readonly string[] Statuses = ["open", "partially_paid", "paid", "overdue", "disputed", "written_off"];
    private static readonly string[] Booleans = ["1", "0", "true", "false"];

    /// <summary>
    /// Initializes a new instance of the <see cref="ReceivablesFilterValidator{T}"/> class.
    /// </summary>
    /// <param name="filter">Reads the filter of the query.</param>
    /// <param name="contacts">The contact repository (tenant scoped).</param>
    protected ReceivablesFilterValidator(Func<T, ReceivablesFilter> filter, IRepository<Contact> contacts)
    {
        ArgumentNullException.ThrowIfNull(filter);
        ArgumentNullException.ThrowIfNull(contacts);
        _ = When(q => filter(q).CustomerId is not null, () =>
            RuleFor(q => filter(q).CustomerId)
                .MustAsync(async (id, cancellationToken) => await contacts.AnyAsync(c => c.Id == id, cancellationToken).ConfigureAwait(false))
                .WithMessage("The selected customer id is invalid.")
                .OverridePropertyName("customer_id"));
        Member(q => filter(q).Currency, "currency", value => value.Trim().Length == 3, "The currency field must be 3 characters.");
        Member(q => filter(q).Status, "status", value => Statuses.Contains(value, StringComparer.Ordinal), "The selected status is invalid.");
        Member(q => filter(q).DocumentType, "document_type", value => DocumentTypes.Contains(value, StringComparer.Ordinal), "The selected document type is invalid.");
        Member(q => filter(q).Bucket, "bucket", value => value.Length <= 20, "The bucket field must not be greater than 20 characters.");
        Member(q => filter(q).OpenOnly, "open_only", value => Booleans.Contains(value, StringComparer.OrdinalIgnoreCase), "The open only field must be true or false.");
        Range(filter, "due_from", "due_to", f => f.DueFrom, f => f.DueTo);
        Range(filter, "issued_from", "issued_to", f => f.IssuedFrom, f => f.IssuedTo);
        Range(filter, "value_from", "value_to", f => f.ValueFrom, f => f.ValueTo);
        Range(filter, "from", "to", f => f.From, f => f.To);
    }

    private static string Label(string field) => field.Replace('_', ' ');

    private static bool EndsAfterStart(string? from, string? to)
    {
        var start = ReceivablesFilterParser.Day(from);
        var end = ReceivablesFilterParser.Day(to);
        return start is null || end is null || end >= start;
    }

    private void Member(Func<T, string?> read, string name, Func<string, bool> accepts, string message)
    {
        _ = RuleFor(q => read(q))
            .Must(value => accepts(value!))
            .WithMessage(message)
            .When(q => !string.IsNullOrWhiteSpace(read(q)))
            .OverridePropertyName(name);
    }

    private void Range(Func<T, ReceivablesFilter> filter, string fromName, string toName, Func<ReceivablesFilter, string?> from, Func<ReceivablesFilter, string?> to)
    {
        Member(q => from(filter(q)), fromName, value => ReceivablesFilterParser.Day(value) is not null, "The " + Label(fromName) + " field must be a valid date.");
        Member(q => to(filter(q)), toName, value => ReceivablesFilterParser.Day(value) is not null, "The " + Label(toName) + " field must be a valid date.");
        _ = RuleFor(q => to(filter(q)))
            .Must((q, _) => EndsAfterStart(from(filter(q)), to(filter(q))))
            .WithMessage("The " + Label(toName) + " field must be a date after or equal to " + Label(fromName) + ".")
            .OverridePropertyName(toName);
    }
}
""")

gen("ReceivablesSync", """
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Synchronizes the receivable items with the invoices and saves them, so the following queries read them back.
/// </summary>
/// <param name="synchronizer">The item synchronizer (it syncs once per scope).</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReceivablesSync(ReceivableItemSynchronizer synchronizer, IUnitOfWork unitOfWork)
{
    /// <summary>
    /// Creates the missing items of a customer (or of all the customers) and saves them.
    /// </summary>
    /// <param name="customerId">The customer, or <see langword="null"/> for all of them.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the items are saved.</returns>
    public async Task EnsureAsync(Guid? customerId, CancellationToken cancellationToken)
    {
        await synchronizer.SyncAsync(customerId, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
""")

gen("ReceivablesCustomers", """
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Looks a customer up for the customer scoped endpoints.
/// </summary>
public static class ReceivablesCustomers
{
    /// <summary>
    /// Loads a customer of the tenant.
    /// </summary>
    /// <param name="contacts">The contact repository (tenant scoped).</param>
    /// <param name="customerId">The identifier to look up.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contact found.</returns>
    /// <exception cref="EntityNotFoundException">The customer does not exist in the tenant.</exception>
    public static Task<Contact> RequireAsync(IRepository<Contact> contacts, Guid customerId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contacts);
        return RequireCoreAsync(contacts, customerId, cancellationToken);
    }

    private static async Task<Contact> RequireCoreAsync(IRepository<Contact> contacts, Guid customerId, CancellationToken cancellationToken)
    {
        var customer = await contacts.GetByIdAsync(customerId, cancellationToken).ConfigureAwait(false);
        return customer ?? throw EntityNotFoundException.For(nameof(Contact), customerId);
    }
}
""")

gen("ReceivableItemListing", """
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// The columns of the receivable items grid.
/// </summary>
public static class ReceivableItemListing
{
    /// <summary>
    /// Gets the column map.
    /// </summary>
    public static GridColumnMap<ReceivableOpenItem> Columns { get; } = new GridColumnMap<ReceivableOpenItem>()
        .Add("id", i => i.Id)
        .Add("customer_id", i => i.CustomerId)
        .Add("invoice_id", i => i.InvoiceId)
        .Add("document_type", i => i.DocumentType)
        .Add("document_number", i => i.DocumentNumber)
        .Add("currency", i => i.Currency)
        .Add("original_amount", i => i.OriginalAmount)
        .Add("open_amount", i => i.OpenAmount)
        .Add("issue_date", i => i.IssueDate)
        .Add("due_date", i => i.DueDate)
        .Add("value_date", i => i.ValueDate)
        .Add("status", i => i.Status)
        .Add("created_at", i => i.CreatedAt);
}
""")

gen("CustomerLedgerListing", """
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// The columns of the customer ledger grid.
/// </summary>
public static class CustomerLedgerListing
{
    /// <summary>
    /// Gets the column map.
    /// </summary>
    public static GridColumnMap<CustomerLedgerEntry> Columns { get; } = new GridColumnMap<CustomerLedgerEntry>()
        .Add("id", e => e.Id)
        .Add("invoice_id", e => e.InvoiceId)
        .Add("entry_number", e => e.EntryNumber)
        .Add("entry_date", e => e.EntryDate)
        .Add("due_date", e => e.DueDate)
        .Add("entry_type", e => e.EntryType)
        .Add("document_reference", e => e.DocumentReference)
        .Add("debit_amount", e => e.DebitAmount)
        .Add("credit_amount", e => e.CreditAmount)
        .Add("balance_after", e => e.BalanceAfter)
        .Add("cleared_amount", e => e.ClearedAmount)
        .Add("currency", e => e.Currency)
        .Add("status", e => e.Status)
        .Add("created_at", e => e.CreatedAt);
}
""")

gen("ReceivableItemFilters", """
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Applies the filters of Laravel "ReceivableItemService::filtered" to the receivable items.
/// </summary>
public static class ReceivableItemFilters
{
    /// <summary>
    /// Applies every filter that is present.
    /// </summary>
    /// <param name="source">The items of the tenant.</param>
    /// <param name="filter">The validated filters.</param>
    /// <param name="today">Today in the calendar of the tenant.</param>
    /// <returns>The filtered query.</returns>
    public static IQueryable<ReceivableOpenItem> Apply(IQueryable<ReceivableOpenItem> source, ReceivablesFilter filter, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(filter);
        var query = ByColumns(source, filter);
        query = ByStatus(query, ReceivablesFilterParser.Text(filter.Status), today);
        query = ByDueDate(query, filter);
        query = ByIssueDate(query, filter);
        query = ByValueDate(query, filter);
        if (ReceivablesFilterParser.Flag(filter.OpenOnly) == true)
        {
            var writtenOff = ReceivableStatus.WrittenOff.ToWire();
            query = query.Where(i => i.OpenAmount > 0m && i.Status != writtenOff);
        }

        return ByBucket(query, ReceivablesFilterParser.Text(filter.Bucket), today);
    }

    private static IQueryable<ReceivableOpenItem> ByColumns(IQueryable<ReceivableOpenItem> source, ReceivablesFilter filter)
    {
        var query = source;
        if (filter.CustomerId is { } customerId)
        {
            query = query.Where(i => i.CustomerId == customerId);
        }

        if (ReceivablesFilterParser.Text(filter.DocumentType) is { } documentType)
        {
            query = query.Where(i => i.DocumentType == documentType);
        }

        if (ReceivablesFilterParser.Text(filter.Currency) is { } currency)
        {
            query = query.Where(i => i.Currency == currency);
        }

        return query;
    }

    private static IQueryable<ReceivableOpenItem> ByStatus(IQueryable<ReceivableOpenItem> query, string? status, DateOnly today)
    {
        var open = ReceivableStatus.Open.ToWire();
        var partial = ReceivableStatus.PartiallyPaid.ToWire();
        var overdue = ReceivableStatus.Overdue.ToWire();
        return status switch
        {
            null => query,
            _ when string.Equals(status, overdue, StringComparison.Ordinal) => query.Where(i => (i.Status == open || i.Status == partial) && i.DueDate < today),
            _ when string.Equals(status, open, StringComparison.Ordinal) || string.Equals(status, partial, StringComparison.Ordinal) => query.Where(i => i.Status == status && i.DueDate >= today),
            _ => query.Where(i => i.Status == status),
        };
    }

    private static IQueryable<ReceivableOpenItem> ByDueDate(IQueryable<ReceivableOpenItem> query, ReceivablesFilter filter)
    {
        var result = query;
        if (ReceivablesFilterParser.Day(filter.DueFrom) is { } from)
        {
            result = result.Where(i => i.DueDate >= from);
        }

        if (ReceivablesFilterParser.Day(filter.DueTo) is { } to)
        {
            result = result.Where(i => i.DueDate <= to);
        }

        return result;
    }

    private static IQueryable<ReceivableOpenItem> ByIssueDate(IQueryable<ReceivableOpenItem> query, ReceivablesFilter filter)
    {
        var result = query;
        if (ReceivablesFilterParser.Day(filter.IssuedFrom) is { } from)
        {
            result = result.Where(i => i.IssueDate >= from);
        }

        if (ReceivablesFilterParser.Day(filter.IssuedTo) is { } to)
        {
            result = result.Where(i => i.IssueDate <= to);
        }

        return result;
    }

    private static IQueryable<ReceivableOpenItem> ByValueDate(IQueryable<ReceivableOpenItem> query, ReceivablesFilter filter)
    {
        var result = query;
        if (ReceivablesFilterParser.Day(filter.ValueFrom) is { } from)
        {
            result = result.Where(i => i.ValueDate >= from);
        }

        if (ReceivablesFilterParser.Day(filter.ValueTo) is { } to)
        {
            result = result.Where(i => i.ValueDate <= to);
        }

        return result;
    }

    private static IQueryable<ReceivableOpenItem> ByBucket(IQueryable<ReceivableOpenItem> query, string? key, DateOnly today)
    {
        if (key is null)
        {
            return query;
        }

        var bucket = ReceivableAgingReader.Engine().Buckets.FirstOrDefault(b => string.Equals(b.Key, key, StringComparison.Ordinal));
        if (bucket is null)
        {
            return query.Where(_ => false);
        }

        var writtenOff = ReceivableStatus.WrittenOff.ToWire();
        var open = query.Where(i => i.OpenAmount > 0m && i.Status != writtenOff);
        if (string.Equals(bucket.Key, AgingBucketEngine.Current, StringComparison.Ordinal))
        {
            return open.Where(i => i.DueDate >= today);
        }

        var newest = today.AddDays(-bucket.From);
        var bounded = open.Where(i => i.DueDate <= newest);
        if (bucket.To is not { } last)
        {
            return bounded;
        }

        var oldest = today.AddDays(-last);
        return bounded.Where(i => i.DueDate >= oldest);
    }
}
""")

gen("ReceivableItemViews", """
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Builds the detail view of a receivable item: the item and its allocations (live and reversed).
/// </summary>
public static class ReceivableItemViews
{
    /// <summary>
    /// Builds the detail of an item.
    /// </summary>
    /// <param name="settlements">The allocation repository.</param>
    /// <param name="item">The item.</param>
    /// <param name="today">Today in the calendar of the tenant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The item with its allocations ordered by value date.</returns>
    public static Task<ReceivableItemDto> DetailAsync(IRepository<ReceivableSettlement> settlements, ReceivableOpenItem item, DateOnly today, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(settlements);
        ArgumentNullException.ThrowIfNull(item);
        return DetailCoreAsync(settlements, item, today, cancellationToken);
    }

    private static async Task<ReceivableItemDto> DetailCoreAsync(IRepository<ReceivableSettlement> settlements, ReceivableOpenItem item, DateOnly today, CancellationToken cancellationToken)
    {
        var itemId = item.Id;
        var rows = await settlements.ListAsync(s => s.ReceivableItemId == itemId, cancellationToken).ConfigureAwait(false);
        return ReceivableProjection.ToDto(item, today, rows.OrderBy(s => s.ValueDate).ThenBy(s => s.CreatedAt));
    }
}
""")
print("done")
