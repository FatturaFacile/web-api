// <copyright file="ExpenseValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ExpenseManagement;
using FatturaFacile.Application.Grid;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The validators of the expense management requests.</summary>
public sealed class ExpenseValidatorTests
{
    private static readonly DateTime Start = new(2028, 3, 1, 8, 0, 0, DateTimeKind.Utc);

    /// <summary>The filters of the vehicle rates are limited in length.</summary>
    [Fact]
    public void AciRates_LimitTheFilters()
    {
        var validator = new ListAciRatesQueryValidator();

        Assert.True(validator.Validate(new ListAciRatesQuery(null, null, null, null, null, null)).IsValid);
        var result = validator.Validate(new ListAciRatesQuery(new string('s', 21), new string('v', 41), new string('f', 21), new string('c', 41), new string('q', 101), null));

        Assert.Equal(["source", "vehicle_code", "fuel", "vehicle_class", "q"], result.Errors.Select(e => e.PropertyName));
    }

    /// <summary>The balance needs a real employee identifier when one is sent.</summary>
    [Fact]
    public void Balance_RejectsAnEmptyEmployee()
    {
        var validator = new GetExpenseBalanceQueryValidator();

        Assert.True(validator.Validate(new GetExpenseBalanceQuery(null)).IsValid);
        Assert.True(validator.Validate(new GetExpenseBalanceQuery(Guid.NewGuid())).IsValid);
        Assert.Equal("employee_id", Assert.Single(validator.Validate(new GetExpenseBalanceQuery(Guid.Empty)).Errors).PropertyName);
    }

    /// <summary>The statement line filters accept the known statuses.</summary>
    [Fact]
    public void CardTransactions_AcceptTheKnownStatuses()
    {
        var validator = new ListCardTransactionsQueryValidator();
        var grid = GridRequest.Default;

        Assert.True(validator.Validate(new ListCardTransactionsQuery(grid, null, null)).IsValid);
        Assert.True(validator.Validate(new ListCardTransactionsQuery(grid, string.Empty, null)).IsValid);
        Assert.True(validator.Validate(new ListCardTransactionsQuery(grid, "matched", null)).IsValid);
        Assert.True(validator.Validate(new ListCardTransactionsQuery(grid, "draft", Guid.NewGuid())).IsValid);
        Assert.Equal("status", Assert.Single(validator.Validate(new ListCardTransactionsQuery(grid, "bogus", null)).Errors).PropertyName);
        Assert.Equal("card_account_id", Assert.Single(validator.Validate(new ListCardTransactionsQuery(grid, null, Guid.Empty)).Errors).PropertyName);
    }

    /// <summary>The import needs a card and between one and a thousand valid lines.</summary>
    [Fact]
    public void Import_ChecksTheCardAndEveryLine()
    {
        var validator = new ImportCardTransactionsCommandValidator();
        var good = new ExpenseCardTransactionInput("x-1", "Hotel", new DateOnly(2028, 3, 1), null, 10m, "EUR");

        Assert.True(validator.Validate(new ImportCardTransactionsCommand(Guid.NewGuid(), [good])).IsValid);
        var missing = validator.Validate(new ImportCardTransactionsCommand(null, null));
        var empty = validator.Validate(new ImportCardTransactionsCommand(Guid.NewGuid(), []));
        var tooMany = validator.Validate(new ImportCardTransactionsCommand(Guid.NewGuid(), [.. Enumerable.Repeat(good, 1001)]));
        var broken = validator.Validate(new ImportCardTransactionsCommand(
            Guid.NewGuid(),
            [
                new ExpenseCardTransactionInput(new string('e', 81), new string('m', 201), null, null, null, "EURO"),
                new ExpenseCardTransactionInput(null, " ", new DateOnly(2028, 3, 1), null, 0m, "EU"),
            ]));

        Assert.Equal(["card_account_id", "transactions"], missing.Errors.Select(e => e.PropertyName));
        Assert.Equal("transactions", Assert.Single(empty.Errors).PropertyName);
        Assert.Equal("transactions", Assert.Single(tooMany.Errors).PropertyName);
        var keys = broken.Errors.Select(e => e.PropertyName).ToArray();
        foreach (var key in new[]
        {
            "transactions.0.external_id", "transactions.0.merchant_name", "transactions.0.transaction_date", "transactions.0.amount", "transactions.0.currency",
            "transactions.1.merchant_name", "transactions.1.amount", "transactions.1.currency",
        })
        {
            Assert.Contains(key, keys);
        }
    }

    /// <summary>The reconcile action must be known and a match needs its lines.</summary>
    [Fact]
    public void Reconcile_ChecksTheActionAndTheMatches()
    {
        var validator = new ReconcileCardTransactionCommandValidator();
        var match = new ExpenseCardMatchInput(Guid.NewGuid(), 10m);

        Assert.True(validator.Validate(new ReconcileCardTransactionCommand(Guid.NewGuid(), "match", [match])).IsValid);
        Assert.True(validator.Validate(new ReconcileCardTransactionCommand(Guid.NewGuid(), "ignore", null)).IsValid);
        Assert.True(validator.Validate(new ReconcileCardTransactionCommand(Guid.NewGuid(), "unmatch", [])).IsValid);
        Assert.Equal("action", Assert.Single(validator.Validate(new ReconcileCardTransactionCommand(Guid.NewGuid(), null, null)).Errors).PropertyName);
        Assert.Equal("action", Assert.Single(validator.Validate(new ReconcileCardTransactionCommand(Guid.NewGuid(), "bogus", null)).Errors).PropertyName);
        Assert.Equal("matches", Assert.Single(validator.Validate(new ReconcileCardTransactionCommand(Guid.NewGuid(), "match", null)).Errors).PropertyName);
        Assert.Equal("matches", Assert.Single(validator.Validate(new ReconcileCardTransactionCommand(Guid.NewGuid(), "match", [.. Enumerable.Repeat(match, 51)])).Errors).PropertyName);
        var broken = validator.Validate(new ReconcileCardTransactionCommand(Guid.NewGuid(), "match", [new ExpenseCardMatchInput(null, 0m)]));
        Assert.Equal(["matches.0.expense_line_id", "matches.0.amount"], broken.Errors.Select(e => e.PropertyName));
    }

    /// <summary>A mileage quote needs a distance and a vehicle and checks the optional fields.</summary>
    [Fact]
    public void MileageQuote_ChecksTheJourney()
    {
        var validator = new QuoteMileageQueryValidator();
        var good = new QuoteMileageQuery { DistanceKm = 12m, VehicleClassCode = "PANDA" };

        Assert.True(validator.Validate(good).IsValid);
        Assert.True(validator.Validate(good with { AnnualKmBracket = 15000, CalculationSource = "IT_ACI_TABLE", WaypointAddresses = ["Rome"] }).IsValid);
        Assert.Equal(["distance_km", "vehicle_class_code"], validator.Validate(new QuoteMileageQuery()).Errors.Select(e => e.PropertyName));
        Assert.Equal("distance_km", Assert.Single(validator.Validate(good with { DistanceKm = 0m }).Errors).PropertyName);
        Assert.Equal("distance_km", Assert.Single(validator.Validate(good with { DistanceKm = 100_001m }).Errors).PropertyName);
        Assert.Equal("vehicle_class_code", Assert.Single(validator.Validate(good with { VehicleClassCode = new string('v', 41) }).Errors).PropertyName);
        var broken = validator.Validate(good with
        {
            OriginAddress = new string('a', 301),
            DestinationAddress = new string('a', 301),
            WaypointAddresses = [.. Enumerable.Repeat("x", 21)],
            VehicleMakeModel = new string('m', 161),
            Description = new string('d', 501),
            CalculationSource = "bogus",
            AnnualKmBracket = 999,
        });
        foreach (var key in new[] { "origin_address", "destination_address", "waypoint_addresses", "vehicle_make_model", "description", "calculation_source", "annual_km_bracket" })
        {
            Assert.Contains(key, broken.Errors.Select(e => e.PropertyName));
        }

        Assert.Equal("waypoint_addresses.0", Assert.Single(validator.Validate(good with { WaypointAddresses = [new string('w', 301)] }).Errors).PropertyName);
        Assert.Equal("annual_km_bracket", Assert.Single(validator.Validate(good with { AnnualKmBracket = 100_001 }).Errors).PropertyName);
    }

    /// <summary>A per-diem preview needs a country, a destination, a method and a trip that ends after it starts.</summary>
    [Fact]
    public void PerDiemPreview_ChecksTheTrip()
    {
        var validator = new PreviewPerDiemQueryValidator();
        var good = new PreviewPerDiemQuery
        {
            CountryCode = "IT",
            DestinationType = "domestic",
            AllowanceMethod = "flat_rate",
            TripStartAt = Start,
            TripEndAt = Start.AddHours(10),
        };

        Assert.True(validator.Validate(good).IsValid);
        Assert.Equal(
            ["country_code", "destination_type", "allowance_method", "trip_start_at", "trip_end_at"],
            validator.Validate(new PreviewPerDiemQuery()).Errors.Select(e => e.PropertyName));
        Assert.Equal("country_code", Assert.Single(validator.Validate(good with { CountryCode = "ITA" }).Errors).PropertyName);
        Assert.Equal("destination_type", Assert.Single(validator.Validate(good with { DestinationType = "moon" }).Errors).PropertyName);
        Assert.Equal("allowance_method", Assert.Single(validator.Validate(good with { AllowanceMethod = "moon" }).Errors).PropertyName);
        Assert.Equal("trip_end_at", Assert.Single(validator.Validate(good with { TripEndAt = Start }).Errors).PropertyName);
        Assert.Equal("allowance_rate_per_day", Assert.Single(validator.Validate(good with { AllowanceRatePerDay = -1m }).Errors).PropertyName);
        Assert.Equal("allowance_rate_per_day", Assert.Single(validator.Validate(good with { AllowanceRatePerDay = 100_001m }).Errors).PropertyName);
    }

    /// <summary>The violation filters check the severity, the identifiers and the paging.</summary>
    [Fact]
    public void Violations_CheckTheFilters()
    {
        var validator = new ListPolicyViolationsQueryValidator();

        Assert.True(validator.Validate(new ListPolicyViolationsQuery(null, null, null, 1, null)).IsValid);
        Assert.True(validator.Validate(new ListPolicyViolationsQuery(Guid.NewGuid(), "blocking", Guid.NewGuid(), 2, 100)).IsValid);
        var broken = validator.Validate(new ListPolicyViolationsQuery(Guid.Empty, "bogus", Guid.Empty, 0, 0));

        Assert.Equal(["severity", "report_id", "employee_id", "page", "per_page"], broken.Errors.Select(e => e.PropertyName));
        Assert.Equal("per_page", Assert.Single(validator.Validate(new ListPolicyViolationsQuery(null, null, null, 1, 101)).Errors).PropertyName);
    }
}
