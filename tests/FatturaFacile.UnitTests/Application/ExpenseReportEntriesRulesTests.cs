// <copyright file="ExpenseReportEntriesRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ExpenseManagement;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ExpenseManagement;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The rules of the lines, mileage claims, allowances and decisions of the expense reports.</summary>
public sealed class ExpenseReportEntriesRulesTests
{
    private static readonly Guid Category = Guid.NewGuid();

    /// <summary>A complete line passes the validator.</summary>
    [Fact]
    public void LineValidator_AcceptsACompleteLine()
    {
        var result = new SaveLineCommandValidator().Validate(new SaveLineCommand(Guid.NewGuid(), null, Valid()));

        Assert.True(result.IsValid);
    }

    /// <summary>Every rule of the line reports its field.</summary>
    [Fact]
    public void LineValidator_ReportsEveryBrokenRule()
    {
        var broken = new ExpenseLineInput(
            null,
            Guid.Empty,
            new string('m', 201),
            new string('t', 41),
            new string('d', 501),
            0m,
            "EU",
            0m,
            null,
            101m,
            -1m,
            "cash",
            Guid.Empty,
            null,
            Guid.Empty,
            null,
            Guid.Empty);

        var fields = Fields(new SaveLineCommandValidator().Validate(new SaveLineCommand(Guid.NewGuid(), null, broken)));

        foreach (var field in new[] { "expense_date", "category_id", "merchant_name", "merchant_tax_id", "description", "original_amount", "original_currency", "exchange_rate", "vat_rate", "vat_amount", "payment_method", "corporate_card_transaction_id", "project_id", "receipt_id" })
        {
            Assert.Contains(field, fields);
        }
    }

    /// <summary>Missing fields and an amount above the limit are reported.</summary>
    [Fact]
    public void LineValidator_ReportsMissingFieldsAndHugeAmounts()
    {
        var empty = new ExpenseLineInput(null, null, " ", null, null, null, " ", null, null, null, null, null, null, null, null, null, null);
        var huge = Valid() with { OriginalAmount = 10_000_000_000m };

        var missing = Fields(new SaveLineCommandValidator().Validate(new SaveLineCommand(Guid.NewGuid(), null, empty)));
        var big = new SaveLineCommandValidator().Validate(new SaveLineCommand(Guid.NewGuid(), null, huge)).Errors;

        foreach (var field in new[] { "expense_date", "category_id", "merchant_name", "original_amount", "original_currency", "payment_method" })
        {
            Assert.Contains(field, missing);
        }

        Assert.Equal("original_amount", Assert.Single(big).PropertyName);
    }

    /// <summary>A rejection needs a reason, and the lengths are limited.</summary>
    [Fact]
    public void RejectValidator_NeedsAReason()
    {
        var validator = new RejectReportCommandValidator();

        Assert.True(validator.Validate(new RejectReportCommand(Guid.NewGuid(), "Missing receipts", null)).IsValid);
        Assert.Contains("reason", Fields(validator.Validate(new RejectReportCommand(Guid.NewGuid(), " ", null))));
        Assert.Contains("reason", Fields(validator.Validate(new RejectReportCommand(Guid.NewGuid(), new string('r', 1001), null))));
        Assert.Contains("comment", Fields(validator.Validate(new RejectReportCommand(Guid.NewGuid(), "x", new string('c', 1001)))));
    }

    /// <summary>A mileage claim needs the date and the two ends of the journey on top of the rules of the quote.</summary>
    [Fact]
    public void MileageValidator_NeedsTheJourney()
    {
        var validator = new CreateMileageClaimCommandValidator();
        var good = new QuoteMileageQuery
        {
            ExpenseDate = new DateOnly(2028, 3, 10),
            OriginAddress = "Milan",
            DestinationAddress = "Turin",
            DistanceKm = 10m,
            VehicleClassCode = "FIAT-PANDA-HYBRID",
        };

        Assert.True(validator.Validate(new CreateMileageClaimCommand(Guid.NewGuid(), good)).IsValid);
        var fields = Fields(validator.Validate(new CreateMileageClaimCommand(Guid.NewGuid(), new QuoteMileageQuery { VehicleId = Guid.Empty, ProjectId = Guid.Empty })));
        foreach (var field in new[] { "expense_date", "origin_address", "destination_address", "distance_km", "vehicle_class_code", "vehicle_id", "project_id" })
        {
            Assert.Contains(field, fields);
        }
    }

    /// <summary>An allowance is validated with the rules of the preview.</summary>
    [Fact]
    public void PerDiemValidator_UsesThePreviewRules()
    {
        var validator = new CreatePerDiemCommandValidator();
        var good = new PreviewPerDiemQuery
        {
            CountryCode = "IT",
            DestinationType = ExpenseDestinationTypes.Domestic,
            AllowanceMethod = ExpenseAllowanceMethods.FlatRate,
            TripStartAt = new DateTime(2028, 3, 1, 8, 0, 0, DateTimeKind.Utc),
            TripEndAt = new DateTime(2028, 3, 2, 8, 0, 0, DateTimeKind.Utc),
        };

        Assert.True(validator.Validate(new CreatePerDiemCommand(Guid.NewGuid(), good)).IsValid);
        Assert.Contains("country_code", Fields(validator.Validate(new CreatePerDiemCommand(Guid.NewGuid(), new PreviewPerDiemQuery()))));
        Assert.Contains("trip_end_at", Fields(validator.Validate(new CreatePerDiemCommand(Guid.NewGuid(), good with { TripEndAt = good.TripStartAt }))));
    }

    /// <summary>The totals of a report are copied from its columns.</summary>
    [Fact]
    public void Totals_AreReadFromTheReport()
    {
        var report = new ExpenseReport { TotalAmount = 10m, ReimbursableAmount = 7m, NonReimbursableAmount = 3m, TaxableAmount = 1m };

        Assert.Equal(new ExpenseTotalsDto(10m, 7m, 3m, 1m), ExpenseTotalsDto.Of(report));
        Assert.Throws<ArgumentNullException>(() => ExpenseTotalsDto.Of(null!));
    }

    /// <summary>The addresses of a claim are read from JSON, a malformed column gives none.</summary>
    [Fact]
    public void Addresses_AreReadFromJson()
    {
        Assert.Equal(["Novara", "Vercelli"], ExpenseJson.Addresses("""["Novara","Vercelli"]"""));
        Assert.Empty(ExpenseJson.Addresses(null));
        Assert.Empty(ExpenseJson.Addresses(" "));
        Assert.Empty(ExpenseJson.Addresses("{"));
        Assert.Empty(ExpenseJson.Addresses("null"));
    }

    /// <summary>A mileage claim is mapped with its stops.</summary>
    [Fact]
    public void Mapping_ReadsTheStopsOfAClaim()
    {
        var mapper = new MapperConfiguration(c => c.AddProfile<ExpenseMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();

        var dto = mapper.Map<ExpenseClaimMileageDto>(new ExpenseMileageClaim { OriginAddress = "A", DestinationAddress = "B", WaypointAddressesJson = """["C"]""", DistanceKm = 5m });
        var line = mapper.Map<ExpenseClaimLineDto>(new ExpenseLine { ReceiptId = Guid.NewGuid() });

        Assert.Equal("C", Assert.Single(dto.WaypointAddresses));
        Assert.Equal(5m, dto.DistanceKm);
        Assert.Null(line.Mileage);
        Assert.True(line.HasReceipt);
    }

    /// <summary>The new errors carry their code, field and parameters.</summary>
    [Fact]
    public void Errors_CarryTheirCodes()
    {
        Assert.Equal("expense_per_diem_not_found", ExpenseErrors.PerDiemNotFound().Code);
        Assert.Equal("expense_mileage_claim_not_found", ExpenseErrors.MileageClaimNotFound().Code);
        Assert.Equal("expense_payout_file_not_found", ExpenseErrors.PayoutFileNotFound().Code);
        Assert.Equal("expense_line_is_mileage", ExpenseErrors.LineIsMileage().Code);
        Assert.Equal("exchange_rate", ExpenseErrors.ExchangeRateRequired().Field);
        Assert.Equal("receipt_id", ExpenseErrors.ReceiptInvalid().Field);
        Assert.Equal("corporate_card_transaction_id", ExpenseErrors.CardTransactionInvalid().Field);
        Assert.Equal("expense_card_transaction_exceeded", ExpenseErrors.CardTransactionExceeded("50.00").Code);
        Assert.Equal("lines", ExpenseErrors.ReportEmpty().Field);
        Assert.Contains("3 line(s)", ExpenseErrors.BlockingViolations(3).Message, StringComparison.Ordinal);
        Assert.IsType<DomainException>(ExpenseErrors.ReportEmpty(), exactMatch: false);
    }

    private static List<string> Fields(FluentValidation.Results.ValidationResult result) => result.Errors.ConvertAll(e => e.PropertyName);

    private static ExpenseLineInput Valid() => new(
        new DateOnly(2028, 3, 10),
        Category,
        "Trattoria",
        null,
        null,
        50m,
        "EUR",
        null,
        null,
        10m,
        null,
        ExpensePaymentMethods.EmployeeOutOfPocket,
        null,
        null,
        null,
        null,
        null);
}
