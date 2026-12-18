// <copyright file="ExpenseRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProjectManagement.Expenses;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ProjectManagement;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.ProjectManagement;

/// <summary>The field rules, the pricing and the totals of expense reports, and the receipt files.</summary>
public sealed class ExpenseRulesTests
{
    private static readonly Guid Project = Guid.CreateVersion7();

    /// <summary>A complete report has no failures.</summary>
    [Fact]
    public void Report_Complete_HasNoFailures()
    {
        var failures = new List<ValidationFailure>();

        ExpenseRules.Report(failures, Report(Meal()));

        Assert.Empty(failures);
    }

    /// <summary>An empty request fails on every required field.</summary>
    [Fact]
    public void Report_Empty_FailsOnEveryRequiredField()
    {
        var failures = new List<ValidationFailure>();

        ExpenseRules.Report(failures, new SaveExpenseReportCommand());

        Assert.Equal(["title", "period_start", "period_end", "currency", "items"], failures.Select(f => f.PropertyName));
    }

    /// <summary>The period must be ordered, the currency known and the lines at most 200.</summary>
    [Fact]
    public void Report_PeriodCurrencyAndSize_AreChecked()
    {
        var order = new List<ValidationFailure>();
        var currency = new List<ValidationFailure>();
        var size = new List<ValidationFailure>();

        ExpenseRules.Report(order, Report() with { PeriodEnd = new Optional<DateOnly?>(new DateOnly(2025, 12, 31)) });
        ExpenseRules.Report(currency, Report() with { Currency = new Optional<string?>("USD") });
        ExpenseRules.Report(size, Report([.. Enumerable.Repeat(Meal(), ExpenseRules.MaxItems + 1)]));

        Assert.Equal(["period_end"], order.Select(f => f.PropertyName));
        Assert.Equal(["currency"], currency.Select(f => f.PropertyName));
        Assert.Equal(["items"], size.Select(f => f.PropertyName));
    }

    /// <summary>A line needs a day, a project, a category, a description and an amount.</summary>
    [Fact]
    public void Line_MissingFields_AreReported()
    {
        var failures = new List<ValidationFailure>();

        ExpenseRules.Report(failures, Report(new ExpenseLineInput()));

        Assert.Equal(
            ["items.0.expense_date", "items.0.project_id", "items.0.category_code", "items.0.description", "items.0.amount"],
            failures.Select(f => f.PropertyName));
    }

    /// <summary>A mileage line states kilometres instead of an amount.</summary>
    [Fact]
    public void Line_Mileage_NeedsKilometresNotAmount()
    {
        var failures = new List<ValidationFailure>();
        var mileage = Meal() with { CategoryCode = new Optional<string?>("MILEAGE"), Amount = default };

        ExpenseRules.Report(failures, Report(mileage));
        var withKm = new List<ValidationFailure>();
        ExpenseRules.Report(withKm, Report(mileage with { MileageKm = new Optional<decimal?>(10m) }));

        Assert.Equal(["items.0.mileage_km"], failures.Select(f => f.PropertyName));
        Assert.Empty(withKm);
    }

    /// <summary>A line in another currency states its rate; ranges are enforced.</summary>
    [Fact]
    public void Line_ForeignCurrencyAndRanges_AreChecked()
    {
        var failures = new List<ValidationFailure>();
        var foreign = Meal() with { Currency = new Optional<string?>("EUR"), VatRate = new Optional<decimal?>(101m), Amount = new Optional<decimal?>(0m) };

        ExpenseRules.Report(failures, Report(foreign));

        Assert.Equal(["items.0.amount", "items.0.exchange_rate", "items.0.vat_rate"], failures.Select(f => f.PropertyName).Order(StringComparer.Ordinal));
    }

    /// <summary>A category outside the list fails.</summary>
    [Fact]
    public void Line_UnknownCategory_Fails()
    {
        var failures = new List<ValidationFailure>();

        ExpenseRules.Report(failures, Report(Meal() with { CategoryCode = new Optional<string?>("YACHT") }));

        Assert.Equal(["items.0.category_code"], failures.Select(f => f.PropertyName));
    }

    /// <summary>A mileage line is priced as kilometres times the default rate of its currency, or the stated rate.</summary>
    [Fact]
    public void Price_Mileage_IsKilometresTimesRate()
    {
        var mileage = Meal() with { CategoryCode = new Optional<string?>("MILEAGE"), MileageKm = new Optional<decimal?>(100m) };

        var chf = ExpenseRules.Price(mileage, "CHF", "items.0.amount");
        var eur = ExpenseRules.Price(mileage with { Currency = new Optional<string?>("EUR"), ExchangeRate = new Optional<decimal?>(0.95m) }, "CHF", "items.0.amount");
        var own = ExpenseRules.Price(mileage with { MileageRate = new Optional<decimal?>(0.5m) }, "CHF", "items.0.amount");

        Assert.Equal(70m, chf.Amount);
        Assert.Equal(100m, chf.MileageKm);
        Assert.Equal(0.7m, chf.MileageRate);
        Assert.Equal(45m, eur.Amount);
        Assert.Equal(0.95m, eur.ExchangeRate);
        Assert.Equal(50m, own.Amount);
    }

    /// <summary>The VAT is the part of the gross amount above the net, rounded to cents.</summary>
    [Fact]
    public void Price_Vat_IsExtractedFromTheGrossAmount()
    {
        var taxed = ExpenseRules.Price(Meal() with { VatRate = new Optional<decimal?>(8.1m) }, "CHF", "amount");
        var untaxed = ExpenseRules.Price(Meal(), "CHF", "amount");

        Assert.Equal(8.99m, taxed.VatAmount);
        Assert.Equal(8.1m, taxed.VatRate);
        Assert.Equal(120m, taxed.Amount);
        Assert.Equal("CHF", taxed.Currency);
        Assert.Equal(1m, taxed.ExchangeRate);
        Assert.Equal(0m, untaxed.VatAmount);
        Assert.Null(untaxed.MileageKm);
    }

    /// <summary>An amount that rounds to nothing is refused.</summary>
    [Fact]
    public void Price_AmountBelowACent_IsRefused()
    {
        var tiny = Meal() with { Amount = new Optional<decimal?>(0.001m) };
        var mileage = Meal() with { CategoryCode = new Optional<string?>("MILEAGE"), MileageKm = new Optional<decimal?>(0.01m), MileageRate = new Optional<decimal?>(0.01m) };

        var first = Assert.Throws<FieldRuleViolationException>(() => ExpenseRules.Price(tiny, "CHF", "items.2.amount"));
        _ = Assert.Throws<FieldRuleViolationException>(() => ExpenseRules.Price(mileage, "CHF", "items.0.amount"));

        Assert.Equal("items.2.amount", first.Field);
    }

    /// <summary>The totals add the lines in the currency of the report.</summary>
    [Fact]
    public void Recalculate_AddsTheLinesByPurpose()
    {
        var report = new PrjExpenseReport();
        PrjExpenseItem[] lines =
        [
            new() { Amount = 100m, ExchangeRate = 0.9m, IsBillable = true, IsReimbursable = true },
            new() { Amount = 50m, ExchangeRate = 1m, IsBillable = false, IsReimbursable = true },
            new() { Amount = 10.005m, ExchangeRate = 1m, IsBillable = true, IsReimbursable = false },
        ];

        ExpenseRules.Recalculate(report, lines);

        Assert.Equal(150.01m, report.TotalAmount);
        Assert.Equal(100.01m, report.BillableAmount);
        Assert.Equal(140m, report.ReimbursableAmount);
    }

    /// <summary>A rejection needs a reason of 3 to 1000 characters.</summary>
    [Fact]
    public void Rejection_NeedsAReason()
    {
        var missing = new List<ValidationFailure>();
        var shortReason = new List<ValidationFailure>();
        var valid = new List<ValidationFailure>();

        ExpenseRules.Rejection(missing, new RejectExpenseReportCommand());
        ExpenseRules.Rejection(shortReason, new RejectExpenseReportCommand { Reason = new Optional<string?>("no") });
        ExpenseRules.Rejection(valid, new RejectExpenseReportCommand { Reason = new Optional<string?>("Receipts missing") });

        Assert.Single(missing);
        Assert.Single(shortReason);
        Assert.Empty(valid);
    }

    /// <summary>A receipt is required, small enough, and an image or a PDF by content.</summary>
    [Fact]
    public void Receipt_IsCheckedByContent()
    {
        var none = new List<ValidationFailure>();
        var big = new List<ValidationFailure>();
        var wrong = new List<ValidationFailure>();
        var good = new List<ValidationFailure>();

        ExpenseRules.Receipt(none, file: null);
        ExpenseRules.Receipt(big, new ReceiptUpload("scan.pdf", new byte[(ReceiptRules.MaxKilobytes * 1024) + 1]));
        ExpenseRules.Receipt(wrong, new ReceiptUpload("scan.pdf", "not a pdf"u8.ToArray()));
        ExpenseRules.Receipt(good, new ReceiptUpload("scan.pdf", "%PDF-1.4"u8.ToArray()));

        Assert.Single(none);
        Assert.Single(big);
        Assert.Single(wrong);
        Assert.Empty(good);
    }

    /// <summary>The media type of a receipt needs the extension and the first bytes to agree.</summary>
    [Fact]
    public void ReceiptRules_ContentTypes()
    {
        byte[] webp = [.. "RIFF"u8.ToArray(), 0, 0, 0, 0, .. "WEBP"u8.ToArray(), 0];

        Assert.Equal("application/pdf", ReceiptRules.ContentTypeOf(new ReceiptUpload("a.PDF", "%PDF"u8.ToArray())));
        Assert.Equal("image/jpeg", ReceiptRules.ContentTypeOf(new ReceiptUpload("a.jpg", new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 })));
        Assert.Equal("image/jpeg", ReceiptRules.ContentTypeOf(new ReceiptUpload("a.jpeg", new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 })));
        Assert.Equal("image/png", ReceiptRules.ContentTypeOf(new ReceiptUpload("a.png", new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D })));
        Assert.Equal("image/webp", ReceiptRules.ContentTypeOf(new ReceiptUpload("a.webp", webp)));
        Assert.Null(ReceiptRules.ContentTypeOf(new ReceiptUpload("a.webp", "RIFF"u8.ToArray())));
        Assert.Null(ReceiptRules.ContentTypeOf(new ReceiptUpload("a.png", "%PDF"u8.ToArray())));
        Assert.Null(ReceiptRules.ContentTypeOf(new ReceiptUpload("a.exe", "MZ"u8.ToArray())));
        Assert.Equal("application/pdf", ReceiptRules.ContentTypeOfName("a.pdf"));
        Assert.Equal("image/jpeg", ReceiptRules.ContentTypeOfName("a.jpg"));
        Assert.Equal("image/png", ReceiptRules.ContentTypeOfName("a.png"));
        Assert.Equal("image/webp", ReceiptRules.ContentTypeOfName("a.webp"));
        Assert.Equal("application/octet-stream", ReceiptRules.ContentTypeOfName("a.bin"));
    }

    /// <summary>File names lose their folders and are cut to 255 characters.</summary>
    [Fact]
    public void ReceiptRules_Names()
    {
        Assert.Equal("scan.pdf", ReceiptRules.NameOf(@"C:\temp\scan.pdf"));
        Assert.Equal("scan.pdf", ReceiptRules.NameOf("../a/scan.pdf"));
        Assert.Equal(255, ReceiptRules.NameOf(new string('x', 300) + ".pdf").Length);
        Assert.Equal("pdf", ReceiptRules.ExtensionOf("A/B.PDF"));
        Assert.Equal(string.Empty, ReceiptRules.ExtensionOf("noextension"));
    }

    /// <summary>Only drafts and rejected reports can change.</summary>
    [Fact]
    public void Vocabulary_Editable()
    {
        Assert.True(PrjExpenseVocabulary.IsEditable(PrjExpenseVocabulary.Draft));
        Assert.True(PrjExpenseVocabulary.IsEditable(PrjExpenseVocabulary.Rejected));
        Assert.False(PrjExpenseVocabulary.IsEditable(PrjExpenseVocabulary.Submitted));
        Assert.False(PrjExpenseVocabulary.IsEditable(PrjExpenseVocabulary.Approved));
        Assert.False(PrjExpenseVocabulary.IsEditable(PrjExpenseVocabulary.Paid));
    }

    /// <summary>The failures carry stable codes and the state they refused.</summary>
    [Fact]
    public void Errors_CarryCodes()
    {
        Assert.Equal("prj_expense_locked", ExpenseErrors.Locked("Approved").Code);
        Assert.Equal("prj_expense_approve_only_submitted", ExpenseErrors.ApproveOnlySubmitted("Draft").Code);
        Assert.Equal("prj_expense_reject_only_submitted", ExpenseErrors.RejectOnlySubmitted("Draft").Code);
        Assert.Equal("prj_expense_paid_only_approved", ExpenseErrors.PaidOnlyApproved("Draft").Code);
        Assert.Equal("prj_expense_delete_only_draft", ExpenseErrors.DeleteOnlyDraft("Approved").Code);
        Assert.Equal("prj_project_has_expenses", ExpenseErrors.ProjectHasExpenses().Code);
        Assert.Equal("prj_expense_report_not_found", ExpenseErrors.ReportNotFound().Code);
        Assert.Equal("prj_expense_item_not_found", ExpenseErrors.ItemNotFound().Code);
        Assert.Equal("prj_expense_receipt_not_found", ExpenseErrors.ReceiptNotFound().Code);
        Assert.Equal("prj_expense_no_items", ExpenseErrors.NoItems().Code);
        var rate = ExpenseErrors.FxRateMissing("EUR", new DateOnly(2026, 1, 2));
        Assert.Equal("prj_expense_fx_rate_missing", rate.Code);
        Assert.Equal("2026-01-02", rate.Parameters["date"]);
    }

    private static ExpenseLineInput Meal() => new()
    {
        ExpenseDate = new Optional<DateOnly?>(new DateOnly(2026, 1, 10)),
        ProjectId = new Optional<Guid?>(Project),
        CategoryCode = new Optional<string?>("MEALS"),
        Description = new Optional<string?>("Lunch"),
        Amount = new Optional<decimal?>(120m),
    };

    private static SaveExpenseReportCommand Report(params ExpenseLineInput[] lines) => new()
    {
        Title = new Optional<string?>("Trip"),
        PeriodStart = new Optional<DateOnly?>(new DateOnly(2026, 1, 1)),
        PeriodEnd = new Optional<DateOnly?>(new DateOnly(2026, 1, 31)),
        Currency = new Optional<string?>("CHF"),
        HasItems = new Optional<bool?>(value: true),
        Items = lines,
    };
}
