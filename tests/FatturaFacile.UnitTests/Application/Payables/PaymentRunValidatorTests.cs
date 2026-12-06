// <copyright file="PaymentRunValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Payables;
using FatturaFacile.Domain.Crm;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Payables;

public sealed class PaymentRunValidatorTests : IDisposable
{
    private readonly PayablesHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Criteria_AcceptsAValidBodyForThePreviewAndTheCreation()
    {
        var supplier = _harness.AddSupplier("Acme");
        var input = PayablesHarness.RunCriteria(itemIds: [Guid.NewGuid()], setOffIds: [], suppliers: [supplier.Id], bankAccount: Guid.NewGuid(), notes: "Run");

        Assert.True((await Preview().ValidateAsync(new PreviewPaymentRunQuery(input))).IsValid);
        Assert.True((await Create().ValidateAsync(new CreatePaymentRunCommand(input))).IsValid);
        Assert.True((await Create().ValidateAsync(new CreatePaymentRunCommand(PayablesHarness.RunCriteria(execution: "2027-01-01")))).IsValid);
    }

    [Fact]
    public async Task Criteria_RequiresTheCurrencyAndTheDates()
    {
        var empty = await Create().ValidateAsync(new CreatePaymentRunCommand(new PaymentRunCriteriaInput()));
        var blank = await Preview().ValidateAsync(new PreviewPaymentRunQuery(new PaymentRunCriteriaInput
        {
            Currency = Text("  "),
            CutoffDate = Text(null),
            ExecutionDate = Text(string.Empty),
        }));

        Assert.Equal(["currency", "cutoff_date", "execution_date"], Fields(empty).Order(StringComparer.Ordinal));
        Assert.Equal(["currency", "cutoff_date", "execution_date"], Fields(blank).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Criteria_ReportsEveryInvalidField()
    {
        var input = new PaymentRunCriteriaInput
        {
            Currency = Text("EU"),
            CutoffDate = Text("soon"),
            ExecutionDate = Text("later"),
            Notes = Text(new string('x', 2001)),
            SupplierIds = new Optional<IReadOnlyList<string>?>(["x", Guid.NewGuid().ToString("D")]),
            ItemIds = new Optional<IReadOnlyList<string>?>(["y"]),
            SetOffIds = new Optional<IReadOnlyList<string>?>(["z"]),
        };

        var result = await Create().ValidateAsync(new CreatePaymentRunCommand(input));

        Assert.Equal(
            ["currency", "cutoff_date", "execution_date", "item_ids.0", "notes", "set_off_ids.0", "supplier_ids.0", "supplier_ids.1"],
            Fields(result).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Criteria_RefusesAnExecutionDateInThePast()
    {
        var result = await Create().ValidateAsync(new CreatePaymentRunCommand(PayablesHarness.RunCriteria(execution: "2026-11-30")));

        Assert.Equal(["execution_date"], Fields(result));
    }

    [Fact]
    public async Task Criteria_LimitsTheNumberOfTickedIdentifiers()
    {
        var supplier = _harness.AddSupplier("Acme");
        var tooManySuppliers = PayablesHarness.RunCriteria(suppliers: Enumerable.Repeat(supplier.Id, 501));
        var tooManyItems = PayablesHarness.RunCriteria(itemIds: Enumerable.Repeat(supplier.Id, 2001), setOffIds: Enumerable.Repeat(supplier.Id, 2001));

        var suppliers = await Create().ValidateAsync(new CreatePaymentRunCommand(tooManySuppliers));
        var items = await Create().ValidateAsync(new CreatePaymentRunCommand(tooManyItems));

        Assert.Equal(["supplier_ids"], Fields(suppliers));
        Assert.Equal(["item_ids", "set_off_ids"], Fields(items).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Reject_RequiresAReasonOfThreeToAThousandCharacters()
    {
        var validator = new RejectPaymentRunCommandValidator();
        var id = Guid.NewGuid();

        Assert.True((await validator.ValidateAsync(new RejectPaymentRunCommand(id) { Reason = Text("Cash flow") })).IsValid);
        Assert.Equal(["reason"], Fields(await validator.ValidateAsync(new RejectPaymentRunCommand(id))));
        Assert.Equal(["reason"], Fields(await validator.ValidateAsync(new RejectPaymentRunCommand(id) { Reason = Text("ab") })));
        Assert.Equal(["reason"], Fields(await validator.ValidateAsync(new RejectPaymentRunCommand(id) { Reason = Text(new string('x', 1001)) })));
    }

    [Fact]
    public async Task Cancel_AcceptsNoReasonAndAShortOne()
    {
        var validator = new CancelPaymentRunCommandValidator();
        var id = Guid.NewGuid();

        Assert.True((await validator.ValidateAsync(new CancelPaymentRunCommand(id))).IsValid);
        Assert.True((await validator.ValidateAsync(new CancelPaymentRunCommand(id) { Reason = Text("x") })).IsValid);
        Assert.True((await validator.ValidateAsync(new CancelPaymentRunCommand(id) { Reason = Text(new string('x', 1000)) })).IsValid);
        Assert.Equal(["reason"], Fields(await validator.ValidateAsync(new CancelPaymentRunCommand(id) { Reason = Text(new string('x', 1001)) })));
    }

    [Fact]
    public async Task List_ValidatesTheFilters()
    {
        var validator = new ListPaymentRunsQueryValidator();
        var valid = new PaymentRunsFilter("pending_cfo_approval", Guid.NewGuid().ToString("D"), "100", "3");

        Assert.True((await validator.ValidateAsync(new ListPaymentRunsQuery(GridRequest.Default, new PaymentRunsFilter(null, null, null, null)))).IsValid);
        Assert.True((await validator.ValidateAsync(new ListPaymentRunsQuery(GridRequest.Default, valid))).IsValid);
        var invalid = await validator.ValidateAsync(new ListPaymentRunsQuery(GridRequest.Default, new PaymentRunsFilter("approved", "abc", "101", "0")));

        Assert.Equal(["page", "per_page", "status", "supplier_id"], Fields(invalid).Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Criteria_ResolvesTheDefaultsOfTheLaravelRequest()
    {
        var bare = new PaymentRunCriteriaInput
        {
            Currency = Text(" chf "),
            CutoffDate = Text("2026-12-31"),
            ExecutionDate = Text("2026-12-01"),
        }.ToCriteria();
        var nulls = new PaymentRunCriteriaInput
        {
            Currency = Text("eur"),
            CutoffDate = Text("2026-12-31"),
            ExecutionDate = Text("2026-12-01"),
            IncludeSkonto = new Optional<bool?>(value: null),
            NetCreditNotes = new Optional<bool?>(value: null),
            Notes = Text("   "),
        }.ToCriteria();

        Assert.Equal(("CHF", true, true, null, null, null, null), (bare.Currency, bare.IncludeSkonto, bare.NetCreditNotes, bare.SupplierIds, bare.ItemIds, bare.SetOffIds, bare.Notes));
        Assert.Equal((new DateOnly(2026, 12, 31), new DateOnly(2026, 12, 1)), (bare.CutoffDate, bare.ExecutionDate));
        Assert.Equal((false, false, null), (nulls.IncludeSkonto, nulls.NetCreditNotes, nulls.Notes));
    }

    private static HashSet<string> Fields(ValidationResult result) => [.. result.Errors.Select(e => e.PropertyName)];

    private static Optional<string?> Text(string? value) => new(value);

    private PreviewPaymentRunQueryValidator Preview() => new(_harness.Repository<Contact>(), _harness.Calendar.Object);

    private CreatePaymentRunCommandValidator Create() => new(_harness.Repository<Contact>(), _harness.Calendar.Object);
}
