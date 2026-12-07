// <copyright file="BankStatementValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Banking.Statements;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Banking.Statements;

public sealed class BankStatementValidatorsTests
{
    private readonly BankingHarness _harness = new();

    [Fact]
    public async Task ListStatements_AcceptsKnownFiltersAndRejectsUnknownOnes()
    {
        var validator = new ListBankStatementsQueryValidator();

        Assert.Empty(await FieldsOfAsync(validator, new ListBankStatementsQuery(GridRequest.Default)));
        Assert.Empty(await FieldsOfAsync(validator, new ListBankStatementsQuery(GridRequest.Default, "draft", "camt053", "CH93")));
        Assert.Equal(["status", "source_format", "iban"], await FieldsOfAsync(validator, new ListBankStatementsQuery(GridRequest.Default, "x", "cbi2", new string('a', 35))));
    }

    [Theory]
    [InlineData("a.xml", "<a/>", null, 0)]
    [InlineData("a.CBI", "x", "true", 0)]
    [InlineData("a.txt", "x", "off", 0)]
    [InlineData("a.pdf", "x", null, 1)]
    [InlineData("", "x", null, 1)]
    [InlineData(null, null, null, 1)]
    [InlineData("a.xml", "x", "maybe", 1)]
    public async Task ImportStatement_ChecksTheFileAndTheFlag(string? name, string? content, string? flag, int errors)
    {
        var result = await new ImportBankStatementCommandValidator().ValidateAsync(new ImportBankStatementCommand(name, content, flag));

        Assert.Equal(errors, result.Errors.Count);
    }

    [Fact]
    public async Task ImportStatement_RefusesAFileThatIsTooLargeOrTooLongNamed()
    {
        var validator = new ImportBankStatementCommandValidator();

        var large = await validator.ValidateAsync(new ImportBankStatementCommand("a.xml", new string('a', BankStatementUpload.MaxBytes + 1)));
        var named = await validator.ValidateAsync(new ImportBankStatementCommand(new string('a', 260) + ".xml", "x"));

        Assert.Equal(["file"], Fields(large));
        Assert.Equal(["file"], Fields(named));
    }

    [Fact]
    public async Task ImportIso20022_OnlyAcceptsXml()
    {
        var validator = new ImportIso20022StatementCommandValidator();

        Assert.Empty(await FieldsOfAsync(validator, new ImportIso20022StatementCommand("a.xml", "<a/>")));
        Assert.Equal(["file"], await FieldsOfAsync(validator, new ImportIso20022StatementCommand("a.txt", "x")));
    }

    [Fact]
    public void UploadValidator_RejectsNullExtensions() =>
        Assert.Throws<ArgumentNullException>(() => new NullExtensionsValidator());

    [Fact]
    public async Task Categorize_ChecksTheCategoryTheLedgerCodeAndTheNotes()
    {
        var validator = new CategorizeBankLineCommandValidator(_harness.Posting.Ledger.Accounts);

        Assert.Empty(await FieldsOfAsync(validator, Categorize("bank_fee", "6570", "note")));
        Assert.Empty(await FieldsOfAsync(validator, Categorize("tax", null, null)));
        Assert.Equal(["category"], await FieldsOfAsync(validator, Categorize(null, null, null)));
        Assert.Equal(["category"], await FieldsOfAsync(validator, Categorize("invoice", null, null)));
        Assert.Equal(["ledger_account_code"], await FieldsOfAsync(validator, Categorize("tax", "bad code", null)));
        Assert.Equal(["ledger_account_code"], await FieldsOfAsync(validator, Categorize("tax", "9999", null)));
        Assert.Equal(["notes"], await FieldsOfAsync(validator, Categorize("tax", null, new string('n', 1001))));
        _ = Assert.Throws<ArgumentNullException>(() => new CategorizeBankLineCommandValidator(null!));
    }

    [Fact]
    public async Task Match_ChecksTheInvoiceAndTheDifferenceHandling()
    {
        var customer = _harness.AddInvoice();
        var supplier = _harness.AddPassive();
        var validator = new MatchBankLineCommandValidator(_harness.Invoices, _harness.PassiveInvoices);

        Assert.Empty(await FieldsOfAsync(validator, Match(customer.Id, "write_off")));
        Assert.Empty(await FieldsOfAsync(validator, Match(supplier.Id, null)));
        Assert.Equal(["invoice_id"], await FieldsOfAsync(validator, Match(null, null)));
        Assert.Equal(["invoice_id"], await FieldsOfAsync(validator, Match(Guid.NewGuid(), null)));
        Assert.Equal(["difference_handling"], await FieldsOfAsync(validator, Match(customer.Id, "round")));
        _ = Assert.Throws<ArgumentNullException>(() => new MatchBankLineCommandValidator(null!, _harness.PassiveInvoices));
        _ = Assert.Throws<ArgumentNullException>(() => new MatchBankLineCommandValidator(_harness.Invoices, null!));
    }

    [Fact]
    public async Task TransactionsWorklist_ChecksTheStatusAndTheSharedFilters()
    {
        var statement = _harness.AddStatement();
        var validator = new ListReconciliationTransactionsQueryValidator(_harness.Statements);

        Assert.Empty(await FieldsOfAsync(validator, new ListReconciliationTransactionsQuery("matched", "credit", statement.Id.ToString(), "fee", "1", "25")));
        Assert.Empty(await FieldsOfAsync(validator, new ListReconciliationTransactionsQuery()));
        Assert.Equal(["status"], await FieldsOfAsync(validator, new ListReconciliationTransactionsQuery(Status: "pending")));
        Assert.Equal(
            ["direction", "statement_id", "search", "page", "per_page"],
            await FieldsOfAsync(validator, new ListReconciliationTransactionsQuery(Direction: "x", StatementId: Guid.NewGuid().ToString(), Search: new string('s', 101), Page: "0", PerPage: "4")));
    }

    [Fact]
    public async Task ExceptionsWorklist_ChecksTheCodeAndTheTypeOfTheNumbers()
    {
        var validator = new ListReconciliationExceptionsQueryValidator(_harness.Statements);

        Assert.Empty(await FieldsOfAsync(validator, new ListReconciliationExceptionsQuery("amount_mismatch", Page: "3", PerPage: "100")));
        Assert.Equal(["code"], await FieldsOfAsync(validator, new ListReconciliationExceptionsQuery(Code: "other")));
        Assert.Equal(["statement_id", "page", "per_page"], await FieldsOfAsync(validator, new ListReconciliationExceptionsQuery(StatementId: "nope", Page: "a", PerPage: "b")));
        Assert.Equal(["per_page"], await FieldsOfAsync(validator, new ListReconciliationExceptionsQuery(PerPage: "101")));
        _ = Assert.Throws<ArgumentNullException>(() => new ListReconciliationExceptionsQueryValidator(null!));
    }

    private static string[] Fields(ValidationResult result) => [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal)];

    private static async Task<string[]> FieldsOfAsync<T>(IValidator<T> validator, T instance) =>
        Fields(await validator.ValidateAsync(instance));

    private static CategorizeBankLineCommand Categorize(string? category, string? code, string? notes) =>
        new(Guid.NewGuid()) { Category = Opt.S(category), LedgerAccountCode = Opt.S(code), Notes = Opt.S(notes) };

    private static MatchBankLineCommand Match(Guid? invoice, string? handling) =>
        new(Guid.NewGuid()) { InvoiceId = new Optional<Guid?>(invoice), DifferenceHandling = Opt.S(handling) };

    private sealed class NullExtensionsValidator : BankStatementUploadValidator<ImportBankStatementCommand>
    {
        public NullExtensionsValidator()
            : base(null!)
        {
        }
    }
}
