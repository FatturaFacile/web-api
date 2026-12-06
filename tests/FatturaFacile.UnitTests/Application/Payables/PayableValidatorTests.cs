// <copyright file="PayableValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Payables;
using FatturaFacile.Domain.Crm;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Payables;

public sealed class PayableValidatorTests
{
    private static readonly PayablesAgingFilter NoAging = new(null, null, null, null, null);

    [Fact]
    public async Task Aging_AcceptsEmptyAndValidFilters()
    {
        var valid = new PayablesAgingFilter("2026-03-01", Guid.NewGuid().ToString("D"), "EUR", "true", "de");

        Assert.True((await new GetPayablesAgingQueryValidator().ValidateAsync(new GetPayablesAgingQuery(NoAging))).IsValid);
        Assert.True((await new GetPayablesAgingQueryValidator().ValidateAsync(new GetPayablesAgingQuery(valid))).IsValid);
        Assert.True((await new GetPayablesSummaryQueryValidator().ValidateAsync(new GetPayablesSummaryQuery(valid))).IsValid);
        Assert.True((await new ExportPayablesAgingQueryValidator().ValidateAsync(new ExportPayablesAgingQuery(valid, Spreadsheet: true))).IsValid);
    }

    [Fact]
    public async Task Aging_ReportsEveryInvalidFilter()
    {
        var invalid = new PayablesAgingFilter("soon", "abc", "EU", "maybe", "xx");

        var aging = await new GetPayablesAgingQueryValidator().ValidateAsync(new GetPayablesAgingQuery(invalid));
        var summary = await new GetPayablesSummaryQueryValidator().ValidateAsync(new GetPayablesSummaryQuery(invalid));
        var export = await new ExportPayablesAgingQueryValidator().ValidateAsync(new ExportPayablesAgingQuery(invalid, Spreadsheet: false));

        foreach (var result in new[] { aging, summary, export })
        {
            Assert.Equal(["as_of", "supplier_id", "currency", "detail", "locale"], Fields(result).Order(StringComparer.Ordinal));
        }
    }

    [Fact]
    public async Task Items_AcceptsEmptyAndValidFilters()
    {
        var validator = new ListPayableItemsQueryValidator();
        var valid = new PayableItemsFilter(Guid.NewGuid().ToString("D"), "in_batch", "qr_bill", "EUR", "2026-01-01", "2026-02-01", "1", "false", "text", "50", "2");

        Assert.True((await validator.ValidateAsync(new ListPayableItemsQuery(GridRequest.Default, new PayableItemsFilter(null, null, null, null, null, null, null, null, null, null, null)))).IsValid);
        Assert.True((await validator.ValidateAsync(new ListPayableItemsQuery(GridRequest.Default, valid))).IsValid);
    }

    [Fact]
    public async Task Items_ReportsEveryInvalidFilter()
    {
        var invalid = new PayableItemsFilter("abc", "nope", "x", "EU", "bad", "2025-01-01", "maybe", "maybe", new string('x', 101), "0", "0");

        var result = await new ListPayableItemsQueryValidator().ValidateAsync(new ListPayableItemsQuery(GridRequest.Default, invalid));

        Assert.Equal(
            ["currency", "document_type", "due_from", "open_only", "page", "per_page", "search", "skonto_only", "status", "supplier_id"],
            Fields(result).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Items_RejectsADueWindowThatEndsBeforeItStarts()
    {
        var filter = new PayableItemsFilter(null, null, null, null, "2026-03-01", "2026-01-01", null, null, null, null, null);

        var result = await new ListPayableItemsQueryValidator().ValidateAsync(new ListPayableItemsQuery(GridRequest.Default, filter));

        Assert.Equal(["due_to"], Fields(result));
    }

    [Fact]
    public async Task Batches_ValidatesTheListFilters()
    {
        var validator = new ListPayableBatchesQueryValidator();

        Assert.True((await validator.ValidateAsync(new ListPayableBatchesQuery(GridRequest.Default, new PayableBatchesFilter(null, null, null)))).IsValid);
        Assert.True((await validator.ValidateAsync(new ListPayableBatchesQuery(GridRequest.Default, new PayableBatchesFilter("approved", "100", "3")))).IsValid);
        var invalid = await validator.ValidateAsync(new ListPayableBatchesQuery(GridRequest.Default, new PayableBatchesFilter("nope", "101", "0")));

        Assert.Equal(["page", "per_page", "status"], Fields(invalid).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Reasons_AreRequiredWhereTheLaravelRulesRequireThem()
    {
        var id = Guid.NewGuid();
        var none = Text(null);
        var empty = new Optional<string?>("   ");

        Assert.True((await new ApprovePayableBatchCommandValidator().ValidateAsync(new ApprovePayableBatchCommand(id))).IsValid);
        Assert.True((await new ApprovePayableBatchCommandValidator().ValidateAsync(new ApprovePayableBatchCommand(id) { Reason = Text("Funds available") })).IsValid);
        Assert.Equal(["reason"], Fields(await new ApprovePayableBatchCommandValidator().ValidateAsync(new ApprovePayableBatchCommand(id) { Reason = Text("ab") })));
        Assert.Equal(["reason"], Fields(await new RejectPayableBatchCommandValidator().ValidateAsync(new RejectPayableBatchCommand(id) { Reason = none })));
        Assert.Equal(["reason"], Fields(await new RejectPayableBatchCommandValidator().ValidateAsync(new RejectPayableBatchCommand(id) { Reason = empty })));
        Assert.True((await new RejectPayableBatchCommandValidator().ValidateAsync(new RejectPayableBatchCommand(id) { Reason = Text("Cash flow") })).IsValid);
        Assert.Equal(["reason"], Fields(await new ReleasePayableItemCommandValidator().ValidateAsync(new ReleasePayableItemCommand(id))));
        Assert.Equal(["reason"], Fields(await new ReleasePayableItemCommandValidator().ValidateAsync(new ReleasePayableItemCommand(id) { Reason = Text(new string('x', 1001)) })));
        Assert.True((await new ReleasePayableItemCommandValidator().ValidateAsync(new ReleasePayableItemCommand(id) { Reason = Text(new string('x', 1000)) })).IsValid);
    }

    [Fact]
    public async Task Block_RequiresAKindAndAReason()
    {
        var validator = new BlockPayableItemCommandValidator();
        var id = Guid.NewGuid();

        Assert.True((await validator.ValidateAsync(new BlockPayableItemCommand(id) { Kind = Text("dispute"), Reason = Text("Wrong price") })).IsValid);
        Assert.True((await validator.ValidateAsync(new BlockPayableItemCommand(id) { Kind = Text("block"), Reason = Text("Audit") })).IsValid);
        Assert.Equal(["kind", "reason"], Fields(await validator.ValidateAsync(new BlockPayableItemCommand(id))).Order(StringComparer.Ordinal));
        Assert.Equal(["kind"], Fields(await validator.ValidateAsync(new BlockPayableItemCommand(id) { Kind = Text("pause"), Reason = Text("Audit") })));
    }

    [Fact]
    public async Task Criteria_ArePreviewedLeniently()
    {
        var harness = new PayablesHarness();
        var supplier = harness.AddSupplier("Acme");
        var validator = new PreviewPayableBatchQueryValidator(harness.Repository<Contact>());

        var valid = await validator.ValidateAsync(new PreviewPayableBatchQuery(PayablesHarness.Criteria(supplier: supplier.Id)));
        var empty = await validator.ValidateAsync(new PreviewPayableBatchQuery(new PayableBatchCriteriaInput()));
        var invalid = await validator.ValidateAsync(new PreviewPayableBatchQuery(new PayableBatchCriteriaInput
        {
            CutoffDate = Text("soon"),
            PrioritizeSkonto = new Optional<bool?>(true),
            Currency = Text("EU"),
            SupplierId = new Optional<Guid?>(Guid.NewGuid()),
            ItemIds = new Optional<IReadOnlyList<string>?>(["x"]),
            SetOffIds = new Optional<IReadOnlyList<string>?>([.. Enumerable.Repeat(Guid.NewGuid().ToString("D"), PayableRuleLimits.MaxTicked + 1)]),
        }));

        Assert.True(valid.IsValid);
        Assert.Equal(["cutoff_date", "prioritize_skonto"], Fields(empty).Order(StringComparer.Ordinal));
        Assert.Equal(["currency", "cutoff_date", "item_ids.0", "set_off_ids", "supplier_id"], Fields(invalid).Order(StringComparer.Ordinal));
        harness.Dispose();
    }

    [Fact]
    public async Task Criteria_AreCheckedStrictlyWhenCreating()
    {
        var harness = new PayablesHarness();
        var validator = new CreatePayableBatchCommandValidator(harness.Repository<Contact>());

        var valid = await validator.ValidateAsync(new CreatePayableBatchCommand(PayablesHarness.Criteria([Guid.NewGuid()], [])));
        var missing = await validator.ValidateAsync(new CreatePayableBatchCommand(new PayableBatchCriteriaInput
        {
            CutoffDate = Text("2030-01-01"),
            PrioritizeSkonto = new Optional<bool?>(false),
        }));
        var nulls = await validator.ValidateAsync(new CreatePayableBatchCommand(new PayableBatchCriteriaInput
        {
            CutoffDate = Text("2030-01-01"),
            PrioritizeSkonto = new Optional<bool?>(false),
            ItemIds = new Optional<IReadOnlyList<string>?>(null),
            SetOffIds = new Optional<IReadOnlyList<string>?>(null),
        }));
        var emptyItems = await validator.ValidateAsync(new CreatePayableBatchCommand(PayablesHarness.Criteria([], [])));

        Assert.True(valid.IsValid);
        Assert.Equal(["item_ids", "set_off_ids"], Fields(missing).Order(StringComparer.Ordinal));
        Assert.Equal(["item_ids", "set_off_ids"], Fields(nulls).Order(StringComparer.Ordinal));
        Assert.Equal(["item_ids"], Fields(emptyItems));
        harness.Dispose();
    }

    private static HashSet<string> Fields(ValidationResult result) => [.. result.Errors.Select(e => e.PropertyName)];

    private static Optional<string?> Text(string? value) => new(value);
}
