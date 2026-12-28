// <copyright file="ExpenseReportRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ExpenseManagement;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ExpenseManagement;
using Microsoft.Extensions.Logging.Abstractions;
using ReceiptUpload = FatturaFacile.Application.ProjectManagement.Expenses.ReceiptUpload;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The rules of the expense reports: receipt reading, validators, access, abilities and mapping.</summary>
public sealed class ExpenseReportRulesTests
{
    private static readonly ExpenseViewer Employee = new(Guid.NewGuid(), false, false);
    private static readonly ExpenseViewer Manager = new(Guid.NewGuid(), true, false);
    private static readonly ExpenseViewer Finance = new(Guid.NewGuid(), true, true);

    /// <summary>A receipt without text has no fields and no confidence.</summary>
    [Fact]
    public void Parser_ReturnsNothing_WithoutText()
    {
        Assert.Equal(ExpenseReceiptExtraction.Empty, ExpenseReceiptParser.Parse(null));
        Assert.Equal(ExpenseReceiptExtraction.Empty, ExpenseReceiptParser.Parse("  \n "));
        Assert.Equal(0m, ExpenseReceiptParser.Confidence(ExpenseReceiptExtraction.Empty));
        Assert.Throws<ArgumentNullException>(() => ExpenseReceiptParser.Confidence(null!));
    }

    /// <summary>An Italian receipt gives the merchant, the tax number, the day, the total and the VAT.</summary>
    [Fact]
    public void Parser_ReadsAnItalianReceipt()
    {
        var result = ExpenseReceiptParser.Parse("Trattoria da Mario\r\nPartita IVA IT01234567890\r\nVia Roma 1\r\n12.03.2028\r\nImponibile 45,45\r\nIVA 10% 4,55\r\nTotale complessivo EUR 1.050,00\r\n");

        Assert.Equal("Trattoria da Mario", result.MerchantName);
        Assert.Equal("IT01234567890", result.MerchantTaxId);
        Assert.Equal(new DateOnly(2028, 3, 12), result.ExpenseDate);
        Assert.Equal(1050m, result.TotalAmount);
        Assert.Equal("EUR", result.Currency);
        Assert.Equal(10m, result.VatRate);
        Assert.Equal(4.55m, result.VatAmount);
        Assert.Equal(1m, ExpenseReceiptParser.Confidence(result));
    }

    /// <summary>The Swiss, the German and the French forms of the labels and the amounts are understood.</summary>
    [Fact]
    public void Parser_ReadsSwissAndGermanReceipts()
    {
        var swiss = ExpenseReceiptParser.Parse("Restaurant Sonne\n2028-3-2\nSumme Fr. 1'234.50\nMwSt-Nr. CHE-123.456.789 MWST\nMwSt 7.7% 88.20");
        var french = ExpenseReceiptParser.Parse("Boulangerie\n02/03/2028\nTVA 5,5 % 1,10\nMontant 22,00 €");
        var pounds = ExpenseReceiptParser.Parse("Pub\nTotal £ 12.50");
        var dollars = ExpenseReceiptParser.Parse("Diner\nAmount due $ 9.99");

        Assert.Equal("CHF", swiss.Currency);
        Assert.Equal(new DateOnly(2028, 3, 2), swiss.ExpenseDate);
        Assert.Equal(1234.50m, swiss.TotalAmount);
        Assert.Equal("CHE123456789", swiss.MerchantTaxId);
        Assert.Equal(7.7m, swiss.VatRate);
        Assert.Equal(88.20m, swiss.VatAmount);
        Assert.Equal("EUR", french.Currency);
        Assert.Equal(5.5m, french.VatRate);
        Assert.Equal(1.10m, french.VatAmount);
        Assert.Equal(22m, french.TotalAmount);
        Assert.Equal("GBP", pounds.Currency);
        Assert.Equal(12.50m, pounds.TotalAmount);
        Assert.Equal("USD", dollars.Currency);
        Assert.Equal(9.99m, dollars.TotalAmount);
    }

    /// <summary>Without a total label the largest amount is the total; impossible days, a VAT above the total and an overlong merchant are handled.</summary>
    [Fact]
    public void Parser_FallsBack_AndSkipsWhatIsNotValid()
    {
        var fallback = ExpenseReceiptParser.Parse("Kiosk\n31/02/2028\n3,00\n12,50\nVAT 10% 99,00");
        var trimmed = ExpenseReceiptParser.Parse(new string('m', 250) + "\nTotal 5.00");
        var numbers = ExpenseReceiptParser.Parse("12\n99\n2028-13-45");

        Assert.Null(fallback.ExpenseDate);
        Assert.Equal(99m, fallback.TotalAmount);
        Assert.Null(fallback.VatAmount);
        Assert.Equal("Kiosk", fallback.MerchantName);
        Assert.Equal(200, trimmed.MerchantName!.Length);
        Assert.Equal(5m, trimmed.TotalAmount);
        Assert.Null(numbers.MerchantName);
        Assert.Null(numbers.ExpenseDate);
        Assert.Null(numbers.TotalAmount);
        Assert.Null(numbers.Currency);
        Assert.Null(numbers.MerchantTaxId);
        Assert.Null(numbers.VatRate);
    }

    /// <summary>The receipt types are checked by the extension and the first bytes of the file.</summary>
    [Fact]
    public void ReceiptRules_CheckTheTypes()
    {
        Assert.Equal("application/pdf", ExpenseReceiptRules.ContentTypeOf(new ReceiptUpload("a.PDF", "%PDF-1"u8.ToArray())));
        Assert.Equal("image/jpeg", ExpenseReceiptRules.ContentTypeOf(new ReceiptUpload("a.jpg", new byte[] { 0xFF, 0xD8, 0xFF, 0 })));
        Assert.Equal("image/jpeg", ExpenseReceiptRules.ContentTypeOf(new ReceiptUpload("a.jpeg", new byte[] { 0xFF, 0xD8, 0xFF, 0 })));
        Assert.Equal("image/png", ExpenseReceiptRules.ContentTypeOf(new ReceiptUpload("a.png", new byte[] { 0x89, 0x50, 0x4E, 0x47, 0 })));
        Assert.Equal("image/webp", ExpenseReceiptRules.ContentTypeOf(new ReceiptUpload("a.webp", "RIFFxxxxWEBPyy"u8.ToArray())));
        Assert.Equal("image/heic", ExpenseReceiptRules.ContentTypeOf(new ReceiptUpload("a.heic", "\0\0\0\u0018ftypheic12"u8.ToArray())));
        Assert.Equal("text/plain", ExpenseReceiptRules.ContentTypeOf(new ReceiptUpload("a.txt", "hello"u8.ToArray())));
        Assert.Null(ExpenseReceiptRules.ContentTypeOf(new ReceiptUpload("a.txt", new byte[] { 1, 0, 2 })));
        Assert.Null(ExpenseReceiptRules.ContentTypeOf(new ReceiptUpload("a.pdf", "nope"u8.ToArray())));
        Assert.Null(ExpenseReceiptRules.ContentTypeOf(new ReceiptUpload("a.exe", "MZ"u8.ToArray())));
        Assert.Throws<ArgumentNullException>(() => ExpenseReceiptRules.ContentTypeOf(null!));
    }

    /// <summary>The JSON columns are read, and a broken or empty column gives an empty result.</summary>
    [Fact]
    public void Json_ReadsTheColumns()
    {
        Assert.Equal("daily_cap", Assert.Single(ExpenseJson.Warnings(/*lang=json,strict*/ """[{"code":"daily_cap","params":{"limit":"10"}}]""")).Code);
        Assert.Empty(ExpenseJson.Warnings(null));
        Assert.Empty(ExpenseJson.Warnings("{broken"));
        Assert.Empty(ExpenseJson.Warnings("null"));
        Assert.Equal("fine", ExpenseJson.Payload(/*lang=json,strict*/ """{"comment":"fine"}""")["comment"].GetString());
        Assert.Empty(ExpenseJson.Payload(" "));
        Assert.Empty(ExpenseJson.Payload("{broken"));
        Assert.Empty(ExpenseJson.Payload("null"));
    }

    /// <summary>The report validators check the period, the lengths and the identifiers.</summary>
    [Fact]
    public void ReportValidators_CheckTheFields()
    {
        var create = new CreateReportCommandValidator();
        var update = new UpdateReportCommandValidator();
        var start = new DateOnly(2028, 3, 1);

        Assert.True(create.Validate(new CreateReportCommand("Fair", Guid.NewGuid(), Guid.NewGuid(), start, start, "EUR")).IsValid);
        Assert.Equal(["period_start", "period_end"], create.Validate(new CreateReportCommand(null, null, null, null, null, null)).Errors.Select(e => e.PropertyName));
        Assert.Equal(["period_end"], create.Validate(new CreateReportCommand(null, null, null, start, start.AddDays(-1), null)).Errors.Select(e => e.PropertyName));
        Assert.Equal(["title", "employee_id", "cost_center_id", "currency"], create.Validate(new CreateReportCommand(new string('t', 201), Guid.Empty, Guid.Empty, start, start, "EU")).Errors.Select(e => e.PropertyName));
        Assert.True(update.Validate(new UpdateReportCommand(Guid.NewGuid(), null, null, null, null, null, null)).IsValid);
        Assert.Equal(["period_end"], update.Validate(new UpdateReportCommand(Guid.NewGuid(), null, null, null, start, start.AddDays(-1), null)).Errors.Select(e => e.PropertyName));
    }

    /// <summary>The approval, the payout, the scan and the list validators check their fields.</summary>
    [Fact]
    public void WorkflowValidators_CheckTheFields()
    {
        var approve = new ApproveReportCommandValidator();
        var payout = new ExportPayoutCommandValidator(new FixedClock(new DateTimeOffset(2028, 3, 10, 12, 0, 0, TimeSpan.Zero)));
        var scan = new ScanReceiptCommandValidator();
        var list = new ListReportsQueryValidator();
        var report = Guid.NewGuid();
        var file = new ReceiptUpload("a.txt", "hello"u8.ToArray());

        Assert.True(approve.Validate(new ApproveReportCommand(report, null, null)).IsValid);
        Assert.True(approve.Validate(new ApproveReportCommand(report, 0m, "ok")).IsValid);
        Assert.Equal(["approved_amount", "comment"], approve.Validate(new ApproveReportCommand(report, -1m, new string('c', 1001))).Errors.Select(e => e.PropertyName));
        Assert.True(payout.Validate(new ExportPayoutCommand(report, "payroll", new DateOnly(2028, 3, 10))).IsValid);
        Assert.True(payout.Validate(new ExportPayoutCommand(report, "pain001", null)).IsValid);
        Assert.Equal(["channel"], payout.Validate(new ExportPayoutCommand(report, null, null)).Errors.Select(e => e.PropertyName));
        Assert.Equal(["channel", "execution_date"], payout.Validate(new ExportPayoutCommand(report, "pigeon", new DateOnly(2028, 3, 9))).Errors.Select(e => e.PropertyName));
        Assert.Throws<ArgumentNullException>(() => new ExportPayoutCommandValidator(null!));
        Assert.True(scan.Validate(new ScanReceiptCommand(file, null, null)).IsValid);
        Assert.True(scan.Validate(new ScanReceiptCommand(file, "text", report)).IsValid);
        Assert.Equal(["file"], scan.Validate(new ScanReceiptCommand(null, null, null)).Errors.Select(e => e.PropertyName));
        Assert.Equal(["file"], scan.Validate(new ScanReceiptCommand(new ReceiptUpload("a.txt", new byte[(10240 * 1024) + 1]), null, null)).Errors.Select(e => e.PropertyName));
        Assert.Equal(["file"], scan.Validate(new ScanReceiptCommand(new ReceiptUpload("a.exe", "MZ"u8.ToArray()), null, null)).Errors.Select(e => e.PropertyName));
        Assert.Equal(["ocr_text", "expense_report_id"], scan.Validate(new ScanReceiptCommand(file, new string('x', 20001), Guid.Empty)).Errors.Select(e => e.PropertyName));
        Assert.True(list.Validate(new ListReportsQuery(GridRequest.Default, "draft", Guid.NewGuid(), null, null, "q")).IsValid);
        Assert.True(list.Validate(new ListReportsQuery(GridRequest.Default, "matched", null, null, null, null)).IsValid);
        Assert.Equal(["status", "employee_id", "q"], list.Validate(new ListReportsQuery(GridRequest.Default, "bogus", Guid.Empty, null, null, new string('q', 101))).Errors.Select(e => e.PropertyName));
    }

    /// <summary>Owners and managers see a report; only editable reports are edited and the workflow refuses impossible moves.</summary>
    [Fact]
    public void ReportAccess_DecidesViewingEditingAndMoves()
    {
        var own = new ExpenseReport { UserId = Employee.UserId, Status = ExpenseReportStatuses.Draft };
        var other = new ExpenseReport { UserId = Guid.NewGuid(), Status = ExpenseReportStatuses.Submitted };

        Assert.True(ExpenseReportAccess.CanView(own, Employee));
        Assert.False(ExpenseReportAccess.CanView(other, Employee));
        Assert.True(ExpenseReportAccess.CanView(other, Manager));
        Assert.True(ExpenseReportAccess.CanEdit(own, Employee));
        Assert.False(ExpenseReportAccess.CanEdit(other, Manager));
        Assert.False(ExpenseReportAccess.CanEdit(other, Employee));
        ExpenseReportAccess.EnsureEditable(own);
        Assert.Throws<ConflictException>(() => ExpenseReportAccess.EnsureEditable(other));
        ExpenseReportAccess.EnsureCanMove(other, ExpenseReportStatuses.Approved);
        Assert.Throws<ConflictException>(() => ExpenseReportAccess.EnsureCanMove(own, ExpenseReportStatuses.Approved));
        Assert.Throws<ArgumentNullException>(() => ExpenseReportAccess.CanView(null!, Employee));
        Assert.Throws<ArgumentNullException>(() => ExpenseReportAccess.CanView(own, null!));
        Assert.Throws<ArgumentNullException>(() => ExpenseReportAccess.EnsureEditable(null!));
        Assert.Throws<ArgumentNullException>(() => ExpenseReportAccess.EnsureCanMove(null!, "x"));
    }

    /// <summary>The abilities of a report follow its status and who looks at it.</summary>
    [Fact]
    public void Summary_ComputesTheAbilities()
    {
        var draft = new ExpenseReport { UserId = Employee.UserId, Status = ExpenseReportStatuses.Draft, ReportNumber = "ER-1" };
        var submitted = new ExpenseReport { UserId = Employee.UserId, Status = ExpenseReportStatuses.Submitted };
        var approved = new ExpenseReport { UserId = Employee.UserId, Status = ExpenseReportStatuses.Approved };
        var posted = new ExpenseReport { UserId = Employee.UserId, Status = ExpenseReportStatuses.Posted };
        var empty = new Dictionary<Guid, (int, int)>();
        var names = new Dictionary<Guid, string> { [Employee.UserId] = "Ada" };
        var violations = new Dictionary<Guid, (int, int)> { [draft.Id] = (2, 1) };
        var asEmployee = new ExpenseReportListContext(Employee, names, violations);

        var one = ExpenseReportPresenter.Summary(draft, asEmployee);

        Assert.Equal("Ada", one.Employee!.Name);
        Assert.Equal(2, one.ViolationsCount);
        Assert.Equal(1, one.BlockingViolationsCount);
        Assert.Equal(new ExpenseClaimAbilitiesDto(true, true, false, false), one.Abilities);
        Assert.Equal(new ExpenseClaimAbilitiesDto(false, false, false, false), ExpenseReportPresenter.Summary(submitted, asEmployee).Abilities);
        Assert.Equal(new ExpenseClaimAbilitiesDto(false, false, true, false), ExpenseReportPresenter.Summary(submitted, new ExpenseReportListContext(Manager, names, empty)).Abilities);
        Assert.Equal(new ExpenseClaimAbilitiesDto(false, false, false, true), ExpenseReportPresenter.Summary(approved, new ExpenseReportListContext(Finance, names, empty)).Abilities);
        Assert.Equal(new ExpenseClaimAbilitiesDto(false, false, false, true), ExpenseReportPresenter.Summary(posted, new ExpenseReportListContext(Finance, names, empty)).Abilities);
        Assert.Null(ExpenseReportPresenter.Summary(submitted, new ExpenseReportListContext(Manager, new Dictionary<Guid, string>(), empty)).Employee);
        Assert.Throws<ArgumentNullException>(() => ExpenseReportPresenter.Summary(null!, asEmployee));
        Assert.Throws<ArgumentNullException>(() => ExpenseReportPresenter.Summary(draft, null!));
    }

    /// <summary>The new errors carry their codes and parameters.</summary>
    [Fact]
    public void Errors_CarryTheirCodes()
    {
        Assert.Equal("expense_report_not_found", ExpenseErrors.ReportNotFound().Code);
        Assert.Equal("expense_receipt_not_found", ExpenseErrors.ReceiptNotFound().Code);
        Assert.Equal("employee_id", ExpenseErrors.EmployeeNotFound().Field);
        Assert.Equal("posted", ExpenseErrors.ReportInvalidTransition("draft", "posted").Parameters["to"]);
        Assert.Equal("approved_amount", ExpenseErrors.ApprovedAmountExceedsTotal("10.00").Field);
        Assert.Equal("channel", ExpenseErrors.NothingToPay().Field);
        Assert.Equal("period_end", ExpenseErrors.PeriodReversed().Field);
    }

    /// <summary>The mapping profile maps the lines, the allowances, the history and the payouts of a report.</summary>
    [Fact]
    public void MappingProfile_MapsTheReportParts()
    {
        var configuration = new MapperConfiguration(cfg => cfg.AddProfile<ExpenseMappingProfile>(), NullLoggerFactory.Instance);
        configuration.AssertConfigurationIsValid();
        var mapper = configuration.CreateMapper();
        var receipt = Guid.NewGuid();
        var line = new ExpenseLine
        {
            MerchantName = "Bar",
            ReceiptId = receipt,
            PolicyViolationsJson = /*lang=json,strict*/ """[{"code":"x","severity":"warning","params":{}}]""",
        };
        var allowance = new ExpensePerDiem { WarningsJson = /*lang=json,strict*/ """[{"code":"w","params":{}}]""", CountryCode = "IT" };
        var log = new ExpenseAuditLog { Action = "approved", PayloadJson = /*lang=json,strict*/ """{"a":"b"}""" };
        var payout = new ExpensePayout { Channel = "payroll", TotalAmount = 5m };

        var mappedLine = mapper.Map<ExpenseClaimLineDto>(line);

        Assert.True(mappedLine.HasReceipt);
        Assert.Equal("x", Assert.Single(mappedLine.PolicyViolations).Code);
        Assert.Null(mappedLine.Category);
        Assert.False(mapper.Map<ExpenseClaimLineDto>(new ExpenseLine()).HasReceipt);
        Assert.Equal("w", Assert.Single(mapper.Map<ExpenseClaimPerDiemDto>(allowance).Warnings).Code);
        Assert.Equal("b", mapper.Map<ExpenseClaimAuditDto>(log).Payload["a"].GetString());
        Assert.Equal(5m, mapper.Map<ExpenseClaimPayoutDto>(payout).TotalAmount);
    }

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
