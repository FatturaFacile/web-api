// <copyright file="OpenItemValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Payables;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Payables;

public sealed class OpenItemValidatorTests : IDisposable
{
    private static readonly OpenItemsFilter NoFilter = new(null, null, null, null, null, null, null, null, null, null, null, null);

    private readonly PayablesHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Aging_UsesTheSharedFilterRules()
    {
        var validator = new GetLedgerAgingQueryValidator();
        var valid = new PayablesAgingFilter("2026-03-01", Guid.NewGuid().ToString("D"), "EUR", "true", "de");
        var invalid = new PayablesAgingFilter("soon", "abc", "EU", "maybe", "xx");

        Assert.True((await validator.ValidateAsync(new GetLedgerAgingQuery(valid))).IsValid);
        Assert.Equal(["as_of", "currency", "detail", "locale", "supplier_id"], Fields(await validator.ValidateAsync(new GetLedgerAgingQuery(invalid))).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task List_AcceptsEmptyAndValidFilters()
    {
        var validator = new ListOpenItemsQueryValidator();
        var valid = new OpenItemsFilter(Guid.NewGuid().ToString("D"), "in_proposal", "credit_note", "EUR", "2026-01-01", "2026-02-01", "2026-03-01", "text", "1", "false", "50", "2");

        Assert.True((await validator.ValidateAsync(new ListOpenItemsQuery(GridRequest.Default, NoFilter))).IsValid);
        Assert.True((await validator.ValidateAsync(new ListOpenItemsQuery(GridRequest.Default, valid))).IsValid);
    }

    [Fact]
    public async Task List_ReportsEveryInvalidFilter()
    {
        var invalid = new OpenItemsFilter("abc", "nope", "x", "EU", "bad", "2025-01-01", "soon", new string('x', 101), "maybe", "maybe", "0", "0");

        var result = await new ListOpenItemsQueryValidator().ValidateAsync(new ListOpenItemsQuery(GridRequest.Default, invalid));

        Assert.Equal(
            ["as_of", "currency", "due_from", "kind", "only_payable", "page", "per_page", "search", "skonto_eligible", "status", "supplier_id"],
            Fields(result).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task List_RejectsADueWindowThatEndsBeforeItStarts()
    {
        var filter = NoFilter with { DueFrom = "2026-03-01", DueTo = "2026-01-01" };

        var result = await new ListOpenItemsQueryValidator().ValidateAsync(new ListOpenItemsQuery(GridRequest.Default, filter));

        Assert.Equal(["due_to"], Fields(result));
    }

    [Fact]
    public async Task Show_ValidatesTheAsOfDate()
    {
        var validator = new GetOpenItemQueryValidator();

        Assert.True((await validator.ValidateAsync(new GetOpenItemQuery(Guid.NewGuid(), null))).IsValid);
        Assert.True((await validator.ValidateAsync(new GetOpenItemQuery(Guid.NewGuid(), "2026-03-01"))).IsValid);
        Assert.Equal(["as_of"], Fields(await validator.ValidateAsync(new GetOpenItemQuery(Guid.NewGuid(), "soon"))));
    }

    [Fact]
    public async Task Reasons_AreRequiredAndBounded()
    {
        var hold = new HoldOpenItemCommandValidator();
        var release = new ReleaseOpenItemCommandValidator();

        Assert.Equal(["reason"], Fields(await hold.ValidateAsync(new HoldOpenItemCommand(Guid.NewGuid(), Dispute: true))));
        Assert.Equal(["reason"], Fields(await hold.ValidateAsync(new HoldOpenItemCommand(Guid.NewGuid(), Dispute: false) { Reason = new Optional<string?>("ab") })));
        Assert.Equal(["reason"], Fields(await release.ValidateAsync(new ReleaseOpenItemCommand(Guid.NewGuid()))));
        Assert.Equal(["reason"], Fields(await release.ValidateAsync(new ReleaseOpenItemCommand(Guid.NewGuid()) { Reason = new Optional<string?>(new string('x', 1001)) })));
        Assert.True((await hold.ValidateAsync(new HoldOpenItemCommand(Guid.NewGuid(), Dispute: true) { Reason = new Optional<string?>("Wrong price") })).IsValid);
        Assert.True((await release.ValidateAsync(new ReleaseOpenItemCommand(Guid.NewGuid()) { Reason = new Optional<string?>("Checked") })).IsValid);
    }

    [Theory]
    [InlineData(null, null, true)]
    [InlineData(2.5, 30, true)]
    [InlineData(2.5, 0, true)]
    [InlineData(100.0, 365, true)]
    [InlineData(0.0, 30, false)]
    [InlineData(100.01, 30, false)]
    [InlineData(2.5, -1, false)]
    [InlineData(2.5, 366, false)]
    [InlineData(2.5, null, false)]
    [InlineData(null, 30, false)]
    public async Task SkontoTerms_FollowTheLaravelRules(double? percentage, int? days, bool valid)
    {
        var command = new SetOpenItemSkontoTermsCommand(Guid.NewGuid())
        {
            SkontoPercentage = new Optional<decimal?>((decimal?)percentage),
            SkontoDays = new Optional<int?>(days),
        };

        var result = await new SetOpenItemSkontoTermsCommandValidator().ValidateAsync(command);

        Assert.Equal(valid, result.IsValid);
    }

    [Fact]
    public async Task SkontoTerms_MustBeSentEvenWhenNull()
    {
        var result = await new SetOpenItemSkontoTermsCommandValidator().ValidateAsync(new SetOpenItemSkontoTermsCommand(Guid.NewGuid()));

        Assert.Equal(["skonto_days", "skonto_percentage"], Fields(result).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Create_AcceptsAValidBody()
    {
        var supplier = _harness.AddSupplier("Acme");

        var result = await Validator().ValidateAsync(ValidCreate(supplier.Id));
        var minimal = await Validator().ValidateAsync(new CreateOpenItemCommand
        {
            SupplierId = new Optional<Guid?>(supplier.Id),
            DocumentNumber = new Optional<string?>("M-1"),
            DocumentDate = new Optional<string?>("2026-11-01"),
            DueDate = new Optional<string?>("2026-11-01"),
            Currency = new Optional<string?>("EUR"),
            Amount = new Optional<decimal?>(0.01m),
        });

        Assert.True(result.IsValid);
        Assert.True(minimal.IsValid);
    }

    [Fact]
    public async Task Create_RequiresTheMandatoryFields()
    {
        var result = await Validator().ValidateAsync(new CreateOpenItemCommand());

        Assert.Equal(["amount", "currency", "document_date", "document_number", "due_date", "supplier_id"], Fields(result).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Create_ReportsEveryInvalidField()
    {
        var invalid = new CreateOpenItemCommand
        {
            SupplierId = new Optional<Guid?>(Guid.NewGuid()),
            Kind = new Optional<string?>("receipt"),
            DocumentNumber = new Optional<string?>(new string('x', 101)),
            DocumentDate = new Optional<string?>("soon"),
            DueDate = new Optional<string?>("later"),
            Currency = new Optional<string?>("EU"),
            Amount = new Optional<decimal?>(0m),
            CreditorIban = new Optional<string?>("not an iban"),
            SkontoPercentage = new Optional<decimal?>(101m),
            SkontoDays = new Optional<int?>(366),
            Notes = new Optional<string?>(new string('x', 2001)),
        };

        var result = await Validator().ValidateAsync(invalid);

        Assert.Equal(
            ["amount", "creditor_iban", "currency", "document_date", "document_number", "due_date", "kind", "notes", "skonto_days", "skonto_percentage", "supplier_id"],
            Fields(result).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Create_RejectsDatesOutOfOrderAnOverlongIbanAndAHugeAmount()
    {
        var supplier = _harness.AddSupplier("Acme");

        var order = await Validator().ValidateAsync(ValidCreate(supplier.Id) with { DueDate = new Optional<string?>("2026-10-31") });
        var iban = await Validator().ValidateAsync(ValidCreate(supplier.Id) with { CreditorIban = new Optional<string?>("CH93" + new string('0', 40)) });
        var huge = await Validator().ValidateAsync(ValidCreate(supplier.Id) with { Amount = new Optional<decimal?>(10_000_000_000_000m) });

        Assert.Equal(["due_date"], Fields(order));
        Assert.Contains("creditor_iban", Fields(iban));
        Assert.Equal(["amount"], Fields(huge));
    }

    private static CreateOpenItemCommand ValidCreate(Guid supplier) => new()
    {
        SupplierId = new Optional<Guid?>(supplier),
        Kind = new Optional<string?>("credit_note"),
        DocumentNumber = new Optional<string?>("M-1"),
        DocumentDate = new Optional<string?>("2026-11-01"),
        DueDate = new Optional<string?>("2026-12-31"),
        Currency = new Optional<string?>("EUR"),
        Amount = new Optional<decimal?>(100m),
        CreditorIban = new Optional<string?>("CH93 0076 2011 6238 5295 7"),
        SkontoPercentage = new Optional<decimal?>(2m),
        SkontoDays = new Optional<int?>(30),
        Notes = new Optional<string?>("Rent"),
    };

    private static List<string> Fields(ValidationResult result) => [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal)];

    private CreateOpenItemCommandValidator Validator() => new(_harness.Repository<FatturaFacile.Domain.Crm.Contact>());
}
