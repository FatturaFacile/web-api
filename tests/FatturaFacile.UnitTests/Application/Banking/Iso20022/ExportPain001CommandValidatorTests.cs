// <copyright file="ExportPain001CommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Banking.Iso20022;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Banking.Iso20022;

public sealed class ExportPain001CommandValidatorTests
{
    private static readonly DateOnly Today = new(2026, 7, 5);

    private readonly Pain001World _world = new();
    private readonly Mock<ITenantCalendar> _calendar = new();

    public ExportPain001CommandValidatorTests()
    {
        _calendar.Setup(c => c.TodayAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Today);
    }

    [Fact]
    public async Task Validate_AcceptsAnExistingInvoiceAndTheOptionalFields()
    {
        var invoice = _world.AddInvoice(_world.AddSupplier());
        var bank = _world.AddBank();

        var result = await Validator().ValidateAsync(new ExportPain001Command([invoice.Id.ToString()], "09", "ch", Today, bank.Id));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_RequiresTheInvoices()
    {
        var missing = await Validator().ValidateAsync(new ExportPain001Command(null, null, null, null, null));
        var empty = await Validator().ValidateAsync(new ExportPain001Command([], null, null, null, null));

        Assert.Equal(["invoice_ids"], Names(missing));
        Assert.Equal(["invoice_ids"], Names(empty));
        Assert.Equal("The invoice ids field is required.", missing.Errors[0].ErrorMessage);
        Assert.Equal("The invoice ids field must have at least 1 items.", empty.Errors[0].ErrorMessage);
    }

    [Fact]
    public async Task Validate_RejectsMoreThanTheMaximumNumberOfInvoices()
    {
        var ids = Enumerable.Range(0, ExportPain001CommandValidator.MaxInvoices + 1).Select(_ => Guid.NewGuid().ToString()).ToList();

        var result = await Validator().ValidateAsync(new ExportPain001Command(ids, null, null, null, null));

        Assert.Equal("The invoice ids field must not have more than 500 items.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task Validate_ReportsEachBadInvoiceIdUnderItsIndex()
    {
        var invoice = _world.AddInvoice(_world.AddSupplier());
        var id = invoice.Id.ToString();
        var unknown = Guid.NewGuid().ToString();

        var result = await Validator().ValidateAsync(new ExportPain001Command([id, "not-a-uuid", id, unknown], null, null, null, null));

        Assert.Equal(["invoice_ids.1", "invoice_ids.2", "invoice_ids.3"], Names(result));
        Assert.Contains("valid UUID", Message(result, "invoice_ids.1"), StringComparison.Ordinal);
        Assert.Contains("duplicate", Message(result, "invoice_ids.2"), StringComparison.Ordinal);
        Assert.Contains("selected invoice_ids.3 is invalid", Message(result, "invoice_ids.3"), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Validate_RejectsAnUnknownVersionAndScheme()
    {
        var invoice = _world.AddInvoice(_world.AddSupplier());

        var result = await Validator().ValidateAsync(new ExportPain001Command([invoice.Id.ToString()], "05", "us", null, null));

        Assert.Equal(["scheme", "version"], Names(result));
    }

    [Fact]
    public async Task Validate_AcceptsTodayAndRejectsThePastForTheExecutionDate()
    {
        var invoice = _world.AddInvoice(_world.AddSupplier());
        var ids = new[] { invoice.Id.ToString() };

        var today = await Validator().ValidateAsync(new ExportPain001Command(ids, null, null, Today, null));
        var past = await Validator().ValidateAsync(new ExportPain001Command(ids, null, null, Today.AddDays(-1), null));

        Assert.True(today.IsValid);
        Assert.Equal(["execution_date"], Names(past));
    }

    [Fact]
    public async Task Validate_RejectsAnUnknownBankAccount()
    {
        var invoice = _world.AddInvoice(_world.AddSupplier());

        var result = await Validator().ValidateAsync(new ExportPain001Command([invoice.Id.ToString()], null, null, null, Guid.NewGuid()));

        Assert.Equal(["bank_account_id"], Names(result));
    }

    [Fact]
    public void Constructor_RejectsNullDependencies()
    {
        Assert.Throws<ArgumentNullException>(() => new ExportPain001CommandValidator(null!, _world.Accounts, _calendar.Object));
        Assert.Throws<ArgumentNullException>(() => new ExportPain001CommandValidator(_world.Invoices, null!, _calendar.Object));
        Assert.Throws<ArgumentNullException>(() => new ExportPain001CommandValidator(_world.Invoices, _world.Accounts, null!));
    }

    private static IEnumerable<string> Names(ValidationResult result) =>
        result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal);

    private static string Message(ValidationResult result, string property) =>
        result.Errors.Single(e => string.Equals(e.PropertyName, property, StringComparison.Ordinal)).ErrorMessage;

    private ExportPain001CommandValidator Validator() => new(_world.Invoices, _world.Accounts, _calendar.Object);
}
