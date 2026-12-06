import os

root = r"C:/Users/david/source/repos/forks/forkB/FatturaFacile.Application/Sales/Receivables/Items"
os.makedirs(root, exist_ok=True)


def gen(name, body):
    header = '// <copyright file="{0}.cs" company="Fattura Facile">\n// Copyright (c) Fattura Facile. All rights reserved.\n// </copyright>\n\n'.format(name)
    with open(os.path.join(root, name + ".cs"), "w", encoding="utf-8", newline="\n") as handle:
        handle.write(header + body.strip("\n") + "\n")


NS = "namespace FatturaFacile.Application.Sales.Receivables.Items;\n"


CANDIDATES = [
    ("FatturaFacile.Application.Abstractions", ["ICurrentUserService", "ITenantProvider"]),
    ("FatturaFacile.Application.Exceptions", ["RequestValidationException"]),
    ("FatturaFacile.Application.Grid", ["IGridQuery", "GridResult"]),
    ("FatturaFacile.Application.Sales.Documents", ["ITenantCalendar"]),
    ("FatturaFacile.Domain.Crm", ["Contact"]),
    ("FatturaFacile.Domain.Exceptions", ["EntityNotFoundException"]),
    ("FatturaFacile.Domain.Repositories", ["IRepository"]),
    ("FatturaFacile.Domain.Sales", ["ReceivableOpenItem", "ReceivableSettlement", "CustomerLedgerEntry", "CustomerStatementDispatch"]),
    ("MediatR", ["IRequestHandler"]),
]


def handler(name, request, response, deps, doc, body, usings="", extra="", direct=False):
    """Generates a MediatR handler with the sync wrapper plus core split."""
    nl = chr(10)
    params = (",$" + "    ").replace("$", nl).join("{0} {1}".format(t, n) for t, n, _ in deps)
    docs = nl.join('/// <param name="{0}">{1}</param>'.format(n, d) for _, n, d in deps)
    text = params + response + body + request + "IRequestHandler"
    lines = ["using {0};".format(ns) for ns, tokens in CANDIDATES if any(t in text for t in tokens)]
    gen(name, """
{usings}

{ns}
/// <summary>
/// {doc}
/// </summary>
{docs}
public sealed class {name}(
    {params})
    : IRequestHandler<{request}, {response}>
{{
    /// <inheritdoc />
    public Task<{response}> Handle({request} request, CancellationToken cancellationToken)
    {{
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }}

    private {asyncword}Task<{response}> HandleCoreAsync({request} request, CancellationToken cancellationToken)
    {{
{body}
    }}
}}
""".format(name=name, request=request, response=response, params=params, docs=docs, doc=doc, body=body, usings=nl.join(lines), ns=NS, asyncword="" if direct else "async "))


# ---------------------------------------------------------------- list items
gen("ListReceivableItemsQuery", """
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

{ns}
/// <summary>
/// Lists the receivable items of the tenant.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filter">The validated filters.</param>
public sealed record ListReceivableItemsQuery(GridRequest Grid, ReceivablesFilter Filter) : IQuery<GridResult<ReceivableItemDto>>;
""".format(ns=NS))

gen("ListReceivableItemsQueryValidator", """
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

{ns}
/// <summary>
/// Validates the filters of the receivable items listing.
/// </summary>
/// <param name="contacts">The contact repository (tenant scoped).</param>
public sealed class ListReceivableItemsQueryValidator(IRepository<Contact> contacts) : ReceivablesFilterValidator<ListReceivableItemsQuery>(q => q.Filter, contacts);
""".format(ns=NS))

handler("ListReceivableItemsQueryHandler", "ListReceivableItemsQuery", "GridResult<ReceivableItemDto>", [
    ("IRepository<ReceivableOpenItem>", "items", "The receivable item repository."),
    ("ReceivablesSync", "sync", "The item synchronization."),
    ("ITenantCalendar", "calendar", "The calendar of the tenant."),
    ("IGridQuery", "gridQuery", "The grid query."),
], "Lists the receivable items after synchronizing them with the invoices.", """
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        await sync.EnsureAsync(request.Filter.CustomerId, cancellationToken).ConfigureAwait(false);
        var query = ReceivableItemFilters.Apply(items.Query(), request.Filter, today);
        var result = await gridQuery.ExecuteAsync(
            query.OrderBy(i => i.DueDate).ThenBy(i => i.DocumentNumber).ThenBy(i => i.Id),
            ReceivableItemListing.Columns,
            request.Grid,
            rows => rows,
            cancellationToken).ConfigureAwait(false);
        return result.Map(item => ReceivableProjection.ToDto(item, today, allocations: null));""",
    usings="using FatturaFacile.Application.Sales.Documents;")

# ---------------------------------------------------------------- get item
gen("GetReceivableItemQuery", """
using FatturaFacile.Application.Messaging;

{ns}
/// <summary>
/// Reads one receivable item with its allocations.
/// </summary>
/// <param name="ItemId">The item.</param>
public sealed record GetReceivableItemQuery(Guid ItemId) : IQuery<ReceivableItemDto>;
""".format(ns=NS))

handler("GetReceivableItemQueryHandler", "GetReceivableItemQuery", "ReceivableItemDto", [
    ("IRepository<ReceivableOpenItem>", "items", "The receivable item repository."),
    ("IRepository<ReceivableSettlement>", "settlements", "The allocation repository."),
    ("ITenantCalendar", "calendar", "The calendar of the tenant."),
], "Reads one receivable item with its allocations (live and reversed).", """
        var item = await items.GetByIdAsync(request.ItemId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(ReceivableOpenItem), request.ItemId);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return await ReceivableItemViews.DetailAsync(settlements, item, today, cancellationToken).ConfigureAwait(false);""",
    usings="using FatturaFacile.Application.Sales.Documents;\nusing FatturaFacile.Domain.Exceptions;")

# ---------------------------------------------------------------- dispute
gen("DisputeReceivableItemCommand", """
using FatturaFacile.Application.Messaging;

{ns}
/// <summary>
/// Opens or closes the dispute of a receivable item.
/// </summary>
/// <param name="ItemId">The item.</param>
public sealed record DisputeReceivableItemCommand(Guid ItemId) : ICommand<ReceivableItemDto>, ITransactionalRequest
{{
    /// <summary>
    /// Gets a value indicating whether the item is disputed.
    /// </summary>
    public Optional<bool?> Disputed {{ get; init; }}

    /// <summary>
    /// Gets the reason of the dispute.
    /// </summary>
    public Optional<string?> Reason {{ get; init; }}
}}
""".format(ns=NS))

gen("DisputeReceivableItemCommandValidator", """
using FluentValidation;

{ns}
/// <summary>
/// Validates the dispute of a receivable item.
/// </summary>
public sealed class DisputeReceivableItemCommandValidator : AbstractValidator<DisputeReceivableItemCommand>
{{
    /// <summary>
    /// Initializes a new instance of the <see cref="DisputeReceivableItemCommandValidator"/> class.
    /// </summary>
    public DisputeReceivableItemCommandValidator()
    {{
        _ = RuleFor(c => c.Disputed.Value)
            .NotNull()
            .WithMessage("The disputed field is required.")
            .OverridePropertyName("disputed");
        _ = RuleFor(c => c.Reason.Value)
            .NotEmpty()
            .WithMessage("The reason field is required when disputed is true.")
            .When(c => c.Disputed.Value == true)
            .OverridePropertyName("reason");
        _ = RuleFor(c => c.Reason.Value)
            .MaximumLength(ReceivableOpenItemLimits.DisputeReasonMaxLength)
            .WithMessage("The reason field must not be greater than 500 characters.")
            .OverridePropertyName("reason");
    }}
}}
""".format(ns=NS).replace("ReceivableOpenItemLimits.DisputeReasonMaxLength", "500"))

handler("DisputeReceivableItemCommandHandler", "DisputeReceivableItemCommand", "ReceivableItemDto", [
    ("CreditManagerGuard", "guard", "The credit manager guard."),
    ("ReceivableReconciler", "reconciler", "The reconciler."),
    ("IRepository<ReceivableSettlement>", "settlements", "The allocation repository."),
    ("ITenantCalendar", "calendar", "The calendar of the tenant."),
], "Opens or closes the dispute of a receivable item (credit managers only).", """
        await guard.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var item = await reconciler.SetDisputedAsync(request.ItemId, request.Disputed.Value == true, request.Reason.Value, cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return await ReceivableItemViews.DetailAsync(settlements, item, today, cancellationToken).ConfigureAwait(false);""",
    usings="using FatturaFacile.Application.Sales.Documents;")

# ---------------------------------------------------------------- allocate
gen("AllocationLineInput", """
{ns}
/// <summary>
/// One allocation of the allocate request, as read from the body (every field may be missing before validation).
/// </summary>
/// <param name="ReceivableItemId">The receivable item.</param>
/// <param name="Type">The allocation type.</param>
/// <param name="Amount">The amount.</param>
/// <param name="ValueDate">The value date.</param>
/// <param name="SourceId">The source document.</param>
/// <param name="Reference">The reference.</param>
/// <param name="Notes">The notes.</param>
public sealed record AllocationLineInput(
    Guid? ReceivableItemId,
    string? Type,
    decimal? Amount,
    DateOnly? ValueDate,
    Guid? SourceId,
    string? Reference,
    string? Notes);
""".format(ns=NS))

gen("AllocateReceivablesCommand", """
using FatturaFacile.Application.Messaging;

{ns}
/// <summary>
/// Records allocations against receivable items in one transaction.
/// </summary>
public sealed record AllocateReceivablesCommand : ICommand<AllocationResultDto>, ITransactionalRequest
{{
    /// <summary>
    /// Gets the allocations.
    /// </summary>
    public Optional<IReadOnlyList<AllocationLineInput>?> Allocations {{ get; init; }}
}}
""".format(ns=NS))

gen("AllocationLineChecks", """
using System.Globalization;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

{ns}
/// <summary>
/// Validates the lines of the allocate request.
/// </summary>
public static class AllocationLineChecks
{{
    /// <summary>
    /// The longest reference.
    /// </summary>
    public const int ReferenceMaxLength = 100;

    /// <summary>
    /// The longest notes.
    /// </summary>
    public const int NotesMaxLength = 2000;

    private static readonly string[] Types = [.. Enum.GetValues<AllocationType>().Select(t => t.ToWire())];

    /// <summary>
    /// Validates every line and reports the failures on the "allocations.N.field" keys.
    /// </summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="lines">The lines.</param>
    /// <param name="context">The validation context.</param>
    /// <param name="items">The receivable item repository (tenant scoped).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the lines are checked.</returns>
    public static Task ValidateAsync<T>(IReadOnlyList<AllocationLineInput> lines, ValidationContext<T> context, IRepository<ReceivableOpenItem> items, CancellationToken cancellationToken)
    {{
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(items);
        return ValidateCoreAsync(lines, context, items, cancellationToken);
    }}

    private static async Task ValidateCoreAsync<T>(IReadOnlyList<AllocationLineInput> lines, ValidationContext<T> context, IRepository<ReceivableOpenItem> items, CancellationToken cancellationToken)
    {{
        var ids = lines.Where(l => l.ReceivableItemId is not null).Select(l => l.ReceivableItemId!.Value).Distinct().ToList();
        var known = (await items.ListAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false)).Select(i => i.Id).ToHashSet();
        for (var index = 0; index < lines.Count; index++)
        {{
            var key = "allocations." + index.ToString(CultureInfo.InvariantCulture);
            var line = lines[index];
            CheckItem(context, key, line.ReceivableItemId, known);
            CheckType(context, key, line.Type);
            CheckAmount(context, key, line.Amount);
            if (line.ValueDate is null)
            {{
                context.AddFailure(key + ".value_date", "The allocations value date field is required.");
            }}

            CheckLength(context, key + ".reference", line.Reference, ReferenceMaxLength);
            CheckLength(context, key + ".notes", line.Notes, NotesMaxLength);
        }}
    }}

    private static void CheckItem<T>(ValidationContext<T> context, string key, Guid? itemId, HashSet<Guid> known)
    {{
        if (itemId is not {{ }} id)
        {{
            context.AddFailure(key + ".receivable_item_id", "The allocations receivable item id field is required.");
        }}
        else if (!known.Contains(id))
        {{
            context.AddFailure(key + ".receivable_item_id", "The selected allocations receivable item id is invalid.");
        }}
    }}

    private static void CheckType<T>(ValidationContext<T> context, string key, string? type)
    {{
        if (string.IsNullOrWhiteSpace(type))
        {{
            context.AddFailure(key + ".type", "The allocations type field is required.");
        }}
        else if (!Types.Contains(type.Trim(), StringComparer.Ordinal))
        {{
            context.AddFailure(key + ".type", "The selected allocations type is invalid.");
        }}
    }}

    private static void CheckAmount<T>(ValidationContext<T> context, string key, decimal? amount)
    {{
        if (amount is not {{ }} value)
        {{
            context.AddFailure(key + ".amount", "The allocations amount field is required.");
        }}
        else if (value <= 0m)
        {{
            context.AddFailure(key + ".amount", "The allocations amount field must be greater than 0.");
        }}
        else if (decimal.Round(value, 2, MidpointRounding.AwayFromZero) != value)
        {{
            context.AddFailure(key + ".amount", "The allocations amount field must have 0-2 decimal places.");
        }}
    }}

    private static void CheckLength<T>(ValidationContext<T> context, string key, string? value, int max)
    {{
        if (value is not null && value.Length > max)
        {{
            context.AddFailure(key, "The allocations field must not be greater than " + max.ToString(CultureInfo.InvariantCulture) + " characters.");
        }}
    }}
}}
""".format(ns=NS))

gen("AllocateReceivablesCommandValidator", """
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

{ns}
/// <summary>
/// Validates the allocate request (1 to 100 allocations).
/// </summary>
public sealed class AllocateReceivablesCommandValidator : AbstractValidator<AllocateReceivablesCommand>
{{
    /// <summary>
    /// The most allocations of one request.
    /// </summary>
    public const int MaxAllocations = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="AllocateReceivablesCommandValidator"/> class.
    /// </summary>
    /// <param name="items">The receivable item repository (tenant scoped).</param>
    public AllocateReceivablesCommandValidator(IRepository<ReceivableOpenItem> items)
    {{
        ArgumentNullException.ThrowIfNull(items);
        _ = RuleFor(c => c.Allocations.Value)
            .NotNull()
            .WithMessage("The allocations field is required.")
            .OverridePropertyName("allocations");
        _ = RuleFor(c => c.Allocations.Value)
            .Must(lines => lines!.Count >= 1)
            .WithMessage("The allocations field must have at least 1 items.")
            .When(c => c.Allocations.Value is not null)
            .OverridePropertyName("allocations");
        _ = RuleFor(c => c.Allocations.Value)
            .Must(lines => lines!.Count <= MaxAllocations)
            .WithMessage("The allocations field must not have more than 100 items.")
            .When(c => c.Allocations.Value is not null)
            .OverridePropertyName("allocations");
        _ = When(c => c.Allocations.Value is {{ Count: > 0 and <= MaxAllocations }}, () =>
            RuleFor(c => c.Allocations.Value).CustomAsync((lines, context, cancellationToken) =>
                AllocationLineChecks.ValidateAsync(lines!, context, items, cancellationToken)));
    }}
}}
""".format(ns=NS))

handler("AllocateReceivablesCommandHandler", "AllocateReceivablesCommand", "AllocationResultDto", [
    ("CreditManagerGuard", "guard", "The credit manager guard."),
    ("ReceivableReconciler", "reconciler", "The reconciler."),
    ("ICurrentUserService", "currentUser", "The current user."),
    ("IRepository<ReceivableOpenItem>", "items", "The receivable item repository."),
    ("ITenantCalendar", "calendar", "The calendar of the tenant."),
], "Records the allocations of the request in one transaction (credit managers only).", """
        await guard.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        List<AllocationInput> inputs =
        [
            .. request.Allocations.Value!.Select(l => new AllocationInput(l.ReceivableItemId!.Value, l.Type!.Trim(), l.Amount!.Value, l.ValueDate!.Value, l.SourceId, l.Reference, l.Notes)),
        ];
        var allocations = await reconciler.AllocateManyAsync(inputs, currentUser.UserId, cancellationToken).ConfigureAwait(false);
        var ids = inputs.Select(i => i.ReceivableItemId).Distinct().ToList();
        var touched = await items.ListAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return new AllocationResultDto(
            [.. allocations.Select(ReceivableProjection.ToDto)],
            [.. touched.Select(i => ReceivableProjection.ToDto(i, today, allocations: null))]);""",
    usings="using FatturaFacile.Application.Abstractions;\nusing FatturaFacile.Application.Sales.Documents;")

# ---------------------------------------------------------------- reverse
gen("ReverseReceivableAllocationCommand", """
using FatturaFacile.Application.Messaging;

{ns}
/// <summary>
/// Reverses an allocation.
/// </summary>
/// <param name="AllocationId">The allocation.</param>
public sealed record ReverseReceivableAllocationCommand(Guid AllocationId) : ICommand<ReceivableAllocationDto>, ITransactionalRequest;
""".format(ns=NS))

handler("ReverseReceivableAllocationCommandHandler", "ReverseReceivableAllocationCommand", "ReceivableAllocationDto", [
    ("CreditManagerGuard", "guard", "The credit manager guard."),
    ("ReceivableReconciler", "reconciler", "The reconciler."),
    ("ICurrentUserService", "currentUser", "The current user."),
], "Reverses an allocation (credit managers only).", """
        await guard.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var allocation = await reconciler.ReverseAsync(request.AllocationId, currentUser.UserId, cancellationToken).ConfigureAwait(false);
        return ReceivableProjection.ToDto(allocation);""",
    usings="using FatturaFacile.Application.Abstractions;")

# ---------------------------------------------------------------- ledger
gen("GetReceivableLedgerQuery", """
using FatturaFacile.Application.Messaging;

{ns}
/// <summary>
/// Reads the receivables ledger of a customer.
/// </summary>
/// <param name="CustomerId">The customer.</param>
/// <param name="Filter">The validated filters.</param>
public sealed record GetReceivableLedgerQuery(Guid CustomerId, ReceivablesFilter Filter) : IQuery<ReceivableLedgerDto>;
""".format(ns=NS))

gen("GetReceivableLedgerQueryValidator", """
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

{ns}
/// <summary>
/// Validates the filters of the receivables ledger.
/// </summary>
/// <param name="contacts">The contact repository (tenant scoped).</param>
public sealed class GetReceivableLedgerQueryValidator(IRepository<Contact> contacts) : ReceivablesFilterValidator<GetReceivableLedgerQuery>(q => q.Filter, contacts);
""".format(ns=NS))

handler("GetReceivableLedgerQueryHandler", "GetReceivableLedgerQuery", "ReceivableLedgerDto", [
    ("IRepository<Contact>", "contacts", "The contact repository."),
    ("ReceivablesSync", "sync", "The item synchronization."),
    ("ReceivableLedgerReader", "reader", "The ledger reader."),
], "Reads the receivables ledger of a customer after synchronizing the items.", """
        _ = await ReceivablesCustomers.RequireAsync(contacts, request.CustomerId, cancellationToken).ConfigureAwait(false);
        await sync.EnsureAsync(request.CustomerId, cancellationToken).ConfigureAwait(false);
        var filter = request.Filter;
        var ledgerFilter = new ReceivableLedgerFilter(
            ReceivablesFilterParser.Text(filter.DocumentType),
            ReceivablesFilterParser.Text(filter.Currency),
            ReceivablesFilterParser.Text(filter.Status),
            ReceivablesFilterParser.Day(filter.From),
            ReceivablesFilterParser.Day(filter.To));
        return await reader.LoadAsync(request.CustomerId, ledgerFilter, cancellationToken).ConfigureAwait(false);""")

# ---------------------------------------------------------------- unreconciled
gen("ListUnreconciledPaymentsQuery", """
using FatturaFacile.Application.Messaging;

{ns}
/// <summary>
/// Lists the payments of a customer that are not fully allocated.
/// </summary>
/// <param name="CustomerId">The customer.</param>
public sealed record ListUnreconciledPaymentsQuery(Guid CustomerId) : IQuery<IReadOnlyList<UnreconciledPaymentDto>>;
""".format(ns=NS))

handler("ListUnreconciledPaymentsQueryHandler", "ListUnreconciledPaymentsQuery", "IReadOnlyList<UnreconciledPaymentDto>", [
    ("IRepository<Contact>", "contacts", "The contact repository."),
    ("ReceivableReconciler", "reconciler", "The reconciler."),
], "Lists the unreconciled payments of a customer.", """
        _ = await ReceivablesCustomers.RequireAsync(contacts, request.CustomerId, cancellationToken).ConfigureAwait(false);
        return await reconciler.UnreconciledPaymentsAsync(request.CustomerId, cancellationToken).ConfigureAwait(false);""")

# ---------------------------------------------------------------- statement
gen("StatementParty", """
using FatturaFacile.Domain.Receivables;

{ns}
/// <summary>
/// The two parties of a statement.
/// </summary>
/// <param name="Tenant">The issuing tenant.</param>
/// <param name="Customer">The customer.</param>
public sealed record StatementParty(StatementTenantDto Tenant, StatementCustomerDto Customer);
""".format(ns=NS).replace("using FatturaFacile.Domain.Receivables;\n\n", ""))

gen("StatementParties", """
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

{ns}
/// <summary>
/// Loads the tenant and the customer printed on a statement.
/// </summary>
/// <param name="contacts">The contact repository.</param>
/// <param name="tenants">The tenant repository.</param>
/// <param name="tenantProvider">The current tenant.</param>
public sealed class StatementParties(IRepository<Contact> contacts, IRepository<Tenant> tenants, ITenantProvider tenantProvider)
{{
    /// <summary>
    /// Loads the parties; the customer must exist in the tenant.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parties.</returns>
    public async Task<StatementParty> LoadAsync(Guid customerId, CancellationToken cancellationToken)
    {{
        var customer = await ReceivablesCustomers.RequireAsync(contacts, customerId, cancellationToken).ConfigureAwait(false);
        var tenant = tenantProvider.TenantId is {{ }} id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return new StatementParty(
            new StatementTenantDto(tenant?.Id, tenant?.LegalName ?? string.Empty),
            new StatementCustomerDto(customer.Id, customer.DisplayName, customer.Email));
    }}
}}
""".format(ns=NS))

gen("CustomerStatementBuilder", """
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Sales;

{ns}
/// <summary>
/// Builds the customer statement (Laravel "CustomerStatementService::build"): the opening balance, the movements of the
/// period, the closing balance, the open items, the aging and the credit position.
/// </summary>
/// <param name="parties">The tenant and the customer.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="settings">The receivables settings.</param>
/// <param name="sync">The item synchronization.</param>
/// <param name="ledgerReader">The receivables ledger.</param>
/// <param name="aging">The aging reader.</param>
/// <param name="credit">The credit status reader.</param>
public sealed class CustomerStatementBuilder(
    StatementParties parties,
    ITenantCalendar calendar,
    ReceivablesSettings settings,
    ReceivablesSync sync,
    ReceivableLedgerReader ledgerReader,
    ReceivableAgingReader aging,
    CreditStatusReader credit)
{{
    /// <summary>
    /// The months before the end of the period when the start is omitted.
    /// </summary>
    public const int DefaultMonths = 3;

    /// <summary>
    /// Builds the statement of a customer.
    /// </summary>
    /// <param name="customerId">The customer (it must exist in the tenant).</param>
    /// <param name="from">The first day; three months before <paramref name="to"/> by default.</param>
    /// <param name="to">The last day; today of the tenant by default.</param>
    /// <param name="currency">The currency; the default currency of the tenant when omitted.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statement.</returns>
    public async Task<CustomerStatementDto> BuildAsync(Guid customerId, DateOnly? from, DateOnly? to, string? currency, CancellationToken cancellationToken)
    {{
        var party = await parties.LoadAsync(customerId, cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var end = to ?? today;
        var start = from ?? end.AddMonths(-DefaultMonths);
        var code = currency ?? await settings.DefaultCurrencyAsync(cancellationToken).ConfigureAwait(false);
        await sync.EnsureAsync(customerId, cancellationToken).ConfigureAwait(false);
        var ledger = await ledgerReader.LoadAsync(customerId, new ReceivableLedgerFilter(Currency: code), cancellationToken).ConfigureAwait(false);
        var opening = ledger.Movements.LastOrDefault(m => m.Date < start)?.Balance ?? 0m;
        List<LedgerMovementDto> movements = [.. ledger.Movements.Where(m => m.Date >= start && m.Date <= end)];
        var closing = movements.Count > 0 ? movements[^1].Balance : opening;
        var open = await OpenItemsAsync(customerId, code, today, cancellationToken).ConfigureAwait(false);
        var agingDto = await aging.AgingAsync(today, customerId, code, cancellationToken).ConfigureAwait(false);
        var status = await credit.StatusAsync(customerId, cancellationToken).ConfigureAwait(false);
        return new CustomerStatementDto(
            party.Tenant,
            party.Customer,
            code,
            new StatementPeriodDto(start, end),
            today,
            opening,
            movements,
            closing,
            open,
            ReceivablesMath.Round(open.Sum(i => i.OpenAmount)),
            ReceivablesMath.Round(open.Where(i => i.IsOverdue).Sum(i => i.OpenAmount)),
            agingDto,
            new StatementCreditDto(ReceivablesText.MoneyOrNull(status.Limit?.GrantedLimit), status.Exposure.TotalExposure, status.AvailableCredit));
    }}

    private static StatementOpenItemDto ToDto(ReceivableOpenItem item, DateOnly today) => new(
        item.Id,
        item.DocumentType,
        item.DocumentNumber,
        item.IssueDate,
        item.DueDate,
        item.OriginalAmount,
        item.OpenAmount,
        item.DaysPastDue(today),
        item.DueDate < today,
        item.EffectiveStatus(today));

    private async Task<List<StatementOpenItemDto>> OpenItemsAsync(Guid customerId, string currency, DateOnly today, CancellationToken cancellationToken)
    {{
        var items = await aging.OpenItemsAsync(customerId, cancellationToken).ConfigureAwait(false);
        return
        [
            .. items
                .Where(i => i.OpenAmount > 0m && string.Equals(i.Currency, currency, StringComparison.Ordinal))
                .OrderBy(i => i.DueDate)
                .ThenBy(i => i.DocumentNumber, StringComparer.Ordinal)
                .Select(i => ToDto(i, today)),
        ];
    }}
}}
""".format(ns=NS))

gen("StatementFile", """
{ns}
/// <summary>
/// A rendered statement document.
/// </summary>
/// <param name="Content">The bytes of the file.</param>
/// <param name="ContentType">The media type.</param>
/// <param name="FileName">The suggested file name.</param>
#pragma warning disable CA1819 // The record carries the rendered bytes of a file.
public sealed record StatementFile(byte[] Content, string ContentType, string FileName);
#pragma warning restore CA1819
""".format(ns=NS))

gen("ICustomerStatementExporter", """
{ns}
/// <summary>
/// Renders a customer statement as a document (Laravel "CustomerStatementExporter"). The default implementation reports that
/// no renderer is configured.
/// </summary>
public interface ICustomerStatementExporter
{{
    /// <summary>
    /// Renders the statement as a PDF.
    /// </summary>
    /// <param name="statement">The statement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file (statement-{{to}}.pdf).</returns>
    public Task<StatementFile> PdfAsync(CustomerStatementDto statement, CancellationToken cancellationToken);

    /// <summary>
    /// Renders the statement as a spreadsheet.
    /// </summary>
    /// <param name="statement">The statement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file (statement-{{to}}.xlsx).</returns>
    public Task<StatementFile> XlsxAsync(CustomerStatementDto statement, CancellationToken cancellationToken);
}}
""".format(ns=NS))

for kind, cls in (("Get", "GetCustomerStatementQuery"), ("Export", "ExportCustomerStatementQuery")):
    pass

gen("GetCustomerStatementQuery", """
using FatturaFacile.Application.Messaging;

{ns}
/// <summary>
/// Builds the statement of a customer.
/// </summary>
/// <param name="CustomerId">The customer.</param>
/// <param name="Filter">The validated filters (from, to, currency).</param>
public sealed record GetCustomerStatementQuery(Guid CustomerId, ReceivablesFilter Filter) : IQuery<CustomerStatementDto>;
""".format(ns=NS))

gen("ExportCustomerStatementQuery", """
using FatturaFacile.Application.Messaging;

{ns}
/// <summary>
/// Builds the statement of a customer and renders it as a document.
/// </summary>
/// <param name="CustomerId">The customer.</param>
/// <param name="Filter">The validated filters (from, to, currency).</param>
/// <param name="Spreadsheet"><see langword="true"/> for a spreadsheet, <see langword="false"/> for a PDF.</param>
public sealed record ExportCustomerStatementQuery(Guid CustomerId, ReceivablesFilter Filter, bool Spreadsheet) : IQuery<StatementFile>;
""".format(ns=NS))

for cls in ("GetCustomerStatementQuery", "ExportCustomerStatementQuery"):
    gen(cls + "Validator", """
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

{ns}
/// <summary>
/// Validates the filters of the statement.
/// </summary>
/// <param name="contacts">The contact repository (tenant scoped).</param>
public sealed class {cls}Validator(IRepository<Contact> contacts) : ReceivablesFilterValidator<{cls}>(q => q.Filter, contacts);
""".format(ns=NS, cls=cls))

handler("GetCustomerStatementQueryHandler", "GetCustomerStatementQuery", "CustomerStatementDto", [
    ("CustomerStatementBuilder", "builder", "The statement builder."),
], "Builds the statement of a customer.", """
        var filter = request.Filter;
        return builder.BuildAsync(
            request.CustomerId,
            ReceivablesFilterParser.Day(filter.From),
            ReceivablesFilterParser.Day(filter.To),
            ReceivablesFilterParser.Text(filter.Currency),
            cancellationToken);""", direct=True)

handler("ExportCustomerStatementQueryHandler", "ExportCustomerStatementQuery", "StatementFile", [
    ("CustomerStatementBuilder", "builder", "The statement builder."),
    ("ICustomerStatementExporter", "exporter", "The document renderer."),
], "Builds the statement of a customer and renders it as a PDF or a spreadsheet.", """
        var filter = request.Filter;
        var statement = await builder.BuildAsync(
            request.CustomerId,
            ReceivablesFilterParser.Day(filter.From),
            ReceivablesFilterParser.Day(filter.To),
            ReceivablesFilterParser.Text(filter.Currency),
            cancellationToken).ConfigureAwait(false);
        return await (request.Spreadsheet
            ? exporter.XlsxAsync(statement, cancellationToken)
            : exporter.PdfAsync(statement, cancellationToken)).ConfigureAwait(false);""")

# ---------------------------------------------------------------- send
gen("SendCustomerStatementCommand", """
using FatturaFacile.Application.Messaging;

{ns}
/// <summary>
/// Queues the delivery of a customer statement by mail.
/// </summary>
/// <param name="CustomerId">The customer.</param>
public sealed record SendCustomerStatementCommand(Guid CustomerId) : ICommand<StatementDispatchDto>, ITransactionalRequest
{{
    /// <summary>
    /// Gets the first day of the statement.
    /// </summary>
    public Optional<DateOnly?> From {{ get; init; }}

    /// <summary>
    /// Gets the last day of the statement.
    /// </summary>
    public Optional<DateOnly?> To {{ get; init; }}

    /// <summary>
    /// Gets the recipient; the email of the customer when omitted.
    /// </summary>
    public Optional<string?> Recipient {{ get; init; }}

    /// <summary>
    /// Gets the locale of the mail.
    /// </summary>
    public Optional<string?> Locale {{ get; init; }}
}}
""".format(ns=NS))

gen("SendCustomerStatementCommandValidator", """
using FluentValidation;

{ns}
/// <summary>
/// Validates the delivery of a statement.
/// </summary>
public sealed class SendCustomerStatementCommandValidator : AbstractValidator<SendCustomerStatementCommand>
{{
    /// <summary>
    /// The longest recipient.
    /// </summary>
    public const int RecipientMaxLength = 255;

    private static readonly string[] Locales = ["it", "de", "fr", "en"];

    /// <summary>
    /// Initializes a new instance of the <see cref="SendCustomerStatementCommandValidator"/> class.
    /// </summary>
    public SendCustomerStatementCommandValidator()
    {{
        _ = RuleFor(c => c.From.Value)
            .NotNull()
            .WithMessage("The from field is required.")
            .OverridePropertyName("from");
        _ = RuleFor(c => c.To.Value)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The to field is required.")
            .Must((c, to) => c.From.Value is not {{ }} from || to >= from)
            .WithMessage("The to field must be a date after or equal to from.")
            .OverridePropertyName("to");
        _ = RuleFor(c => c.Recipient.Value)
            .EmailAddress()
            .WithMessage("The recipient field must be a valid email address.")
            .MaximumLength(RecipientMaxLength)
            .WithMessage("The recipient field must not be greater than 255 characters.")
            .When(c => !string.IsNullOrEmpty(c.Recipient.Value))
            .OverridePropertyName("recipient");
        _ = RuleFor(c => c.Locale.Value)
            .Must(locale => Locales.Contains(locale, StringComparer.Ordinal))
            .WithMessage("The selected locale is invalid.")
            .When(c => !string.IsNullOrEmpty(c.Locale.Value))
            .OverridePropertyName("locale");
    }}
}}
""".format(ns=NS))

handler("SendCustomerStatementCommandHandler", "SendCustomerStatementCommand", "StatementDispatchDto", [
    ("CreditManagerGuard", "guard", "The credit manager guard."),
    ("IRepository<Contact>", "contacts", "The contact repository."),
    ("IRepository<CustomerStatementDispatch>", "dispatches", "The statement dispatch repository."),
    ("ICurrentUserService", "currentUser", "The current user."),
], "Queues the delivery of a statement. The mail transport is a documented stub: the dispatch is stored as queued.", """
        await guard.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var customer = await ReceivablesCustomers.RequireAsync(contacts, request.CustomerId, cancellationToken).ConfigureAwait(false);
        var recipient = string.IsNullOrWhiteSpace(request.Recipient.Value) ? customer.Email : request.Recipient.Value.Trim();
        if (string.IsNullOrWhiteSpace(recipient))
        {
            throw RequestValidationException.ForField("recipient", "The customer has no email address: provide a recipient.");
        }

        var dispatch = new CustomerStatementDispatch(request.CustomerId, request.From.Value!.Value, request.To.Value!.Value, recipient, string.IsNullOrEmpty(request.Locale.Value) ? "en" : request.Locale.Value);
        dispatch.RequestedByUser(currentUser.UserId);
        await dispatches.AddAsync(dispatch, cancellationToken).ConfigureAwait(false);
        return new StatementDispatchDto(dispatch.Id, dispatch.Status, dispatch.Recipient);""",
    usings="using FatturaFacile.Application.Abstractions;\nusing FatturaFacile.Application.Exceptions;")

# ---------------------------------------------------------------- customer ledger
gen("ListCustomerLedgerEntriesQuery", """
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

{ns}
/// <summary>
/// Lists the ledger entries of a customer.
/// </summary>
/// <param name="CustomerId">The customer.</param>
/// <param name="Grid">The grid request.</param>
public sealed record ListCustomerLedgerEntriesQuery(Guid CustomerId, GridRequest Grid) : IQuery<GridResult<CustomerLedgerEntryDto>>;
""".format(ns=NS))

handler("ListCustomerLedgerEntriesQueryHandler", "ListCustomerLedgerEntriesQuery", "GridResult<CustomerLedgerEntryDto>", [
    ("IRepository<Contact>", "contacts", "The contact repository."),
    ("CustomerLedgerSynchronizer", "synchronizer", "The ledger synchronizer."),
    ("IRepository<CustomerLedgerEntry>", "ledger", "The ledger repository."),
    ("IGridQuery", "gridQuery", "The grid query."),
], "Lists the ledger entries of a customer after synchronizing the ledger with the invoices.", """
        _ = await ReceivablesCustomers.RequireAsync(contacts, request.CustomerId, cancellationToken).ConfigureAwait(false);
        await synchronizer.SyncAsync(request.CustomerId, cancellationToken).ConfigureAwait(false);
        var customerId = request.CustomerId;
        var result = await gridQuery.ExecuteAsync(
            ledger.Query().Where(e => e.CustomerId == customerId).OrderBy(e => e.EntryDate).ThenBy(e => e.CreatedAt).ThenBy(e => e.Id),
            CustomerLedgerListing.Columns,
            request.Grid,
            rows => rows,
            cancellationToken).ConfigureAwait(false);
        return result.Map(ReceivableProjection.ToDto);""")

gen("GetCustomerLedgerAgingQuery", """
using FatturaFacile.Application.Messaging;

{ns}
/// <summary>
/// Computes the aging of the invoices of a customer ledger.
/// </summary>
/// <param name="CustomerId">The customer.</param>
public sealed record GetCustomerLedgerAgingQuery(Guid CustomerId) : IQuery<CustomerLedgerAgingDto>;
""".format(ns=NS))

gen("CustomerLedgerAging", """
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Sales;

{ns}
/// <summary>
/// The aging of a customer ledger (Laravel "CustomerLedgerService::calculateAging").
/// </summary>
public static class CustomerLedgerAging
{{
    private const int Buckets = 5;

    /// <summary>
    /// Buckets the outstanding amount of the open invoice entries.
    /// </summary>
    /// <param name="entries">The ledger entries of the customer.</param>
    /// <param name="today">Today in the calendar of the tenant.</param>
    /// <returns>The buckets.</returns>
    public static LedgerAgingBucketsDto Compute(IEnumerable<CustomerLedgerEntry> entries, DateOnly today)
    {{
        ArgumentNullException.ThrowIfNull(entries);
        var totals = new decimal[Buckets];
        foreach (var entry in entries.Where(IsOpenInvoice))
        {{
            var outstanding = entry.DebitAmount - entry.ClearedAmount;
            if (outstanding > 0m)
            {{
                totals[BucketOf(entry.DueDate, today)] += outstanding;
            }}
        }}

        var overdue = totals[1] + totals[2] + totals[3] + totals[4];
        return new LedgerAgingBucketsDto(
            ReceivablesMath.Round(totals[0]),
            ReceivablesMath.Round(totals[1]),
            ReceivablesMath.Round(totals[2]),
            ReceivablesMath.Round(totals[3]),
            ReceivablesMath.Round(totals[4]),
            ReceivablesMath.Round(overdue),
            ReceivablesMath.Round(totals[0] + overdue));
    }}

    private static bool IsOpenInvoice(CustomerLedgerEntry entry) =>
        string.Equals(entry.EntryType, CustomerLedgerEntry.TypeInvoice, StringComparison.Ordinal)
        && (string.Equals(entry.Status, CustomerLedgerEntry.StatusOpen, StringComparison.Ordinal)
            || string.Equals(entry.Status, CustomerLedgerEntry.StatusPartiallyCleared, StringComparison.Ordinal));

    private static int BucketOf(DateOnly? dueDate, DateOnly today)
    {{
        var days = dueDate is {{ }} due ? today.DayNumber - due.DayNumber : 0;
        return days switch
        {{
            <= 0 => 0,
            <= 30 => 1,
            <= 60 => 2,
            <= 90 => 3,
            _ => 4,
        }};
    }}
}}
""".format(ns=NS))

handler("GetCustomerLedgerAgingQueryHandler", "GetCustomerLedgerAgingQuery", "CustomerLedgerAgingDto", [
    ("IRepository<Contact>", "contacts", "The contact repository."),
    ("CustomerLedgerSynchronizer", "synchronizer", "The ledger synchronizer."),
    ("IRepository<CustomerLedgerEntry>", "ledger", "The ledger repository."),
    ("ITenantCalendar", "calendar", "The calendar of the tenant."),
    ("ITenantProvider", "tenantProvider", "The current tenant."),
], "Computes the aging of the invoices of a customer ledger.", """
        _ = await ReceivablesCustomers.RequireAsync(contacts, request.CustomerId, cancellationToken).ConfigureAwait(false);
        await synchronizer.SyncAsync(request.CustomerId, cancellationToken).ConfigureAwait(false);
        var customerId = request.CustomerId;
        var entries = await ledger.ListAsync(e => e.CustomerId == customerId, cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return new CustomerLedgerAgingDto(customerId, tenantProvider.TenantId, CustomerLedgerAging.Compute(entries, today));""",
    usings="using FatturaFacile.Application.Abstractions;\nusing FatturaFacile.Application.Sales.Documents;")

gen("ReceivableItemsRegistration", """
using Microsoft.Extensions.DependencyInjection;

{ns}
/// <summary>
/// Registers the services of the receivable items, allocations, statements and customer ledger endpoints.
/// </summary>
public static class ReceivableItemsRegistration
{{
    /// <summary>
    /// Adds the scoped services (the handlers and validators are discovered by the layer registration).
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddReceivableItems(this IServiceCollection services)
    {{
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<ReceivablesSync>();
        _ = services.AddScoped<StatementParties>();
        _ = services.AddScoped<CustomerStatementBuilder>();
        return services;
    }}
}}
""".format(ns=NS))
print("done2")
