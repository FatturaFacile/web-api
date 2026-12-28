// <copyright file="MaintenanceRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.AssetManagement.Maintenance;
using FatturaFacile.Application.AssetManagement.Register;
using FatturaFacile.Domain.AssetManagement;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.AssetManagement;

/// <summary>The rules of the maintenance forms and of the asset register.</summary>
public sealed class MaintenanceRulesTests
{
    [Fact]
    public void Statuses_TellWhenAnOrderIsClosedOrTakesParts()
    {
        Assert.True(MaintenanceStatuses.IsClosed(MaintenanceStatuses.Cancelled));
        Assert.False(MaintenanceStatuses.IsClosed(MaintenanceStatuses.Scheduled));
        Assert.True(MaintenanceStatuses.TakesParts(MaintenanceStatuses.InProgress));
        Assert.False(MaintenanceStatuses.TakesParts(MaintenanceStatuses.Completed));
    }

    [Fact]
    public void Plans_RequireNameAndTarget_WhenCreated()
    {
        List<ValidationFailure> failures = [];

        PlanRules.Check(failures, new CreateMaintenancePlanCommand(), creating: true);

        Assert.Equal(["asset_id", "name"], failures.Select(f => f.PropertyName).Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Plans_CheckTheMeterAndTheChecklist()
    {
        List<ValidationFailure> failures = [];
        var fields = new UpdateMaintenancePlanCommand
        {
            TriggerType = new("time_or_meter"),
            MeterCode = new("Bad Code"),
            Checklist = new([new string('x', 501)]),
        };

        PlanRules.Check(failures, fields, creating: false);

        Assert.Equal(["checklist", "meter_code", "meter_interval_units"], failures.Select(f => f.PropertyName).Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Validators_CheckTheBodiesAndQueries()
    {
        var completion = new CompleteWorkOrderCommandValidator().Validate(new CompleteWorkOrderCommand
        {
            LaborCost = new(-1m),
            ConditionAfterMaintenance = new("broken"),
            PartsConsumed = new([new ConsumedPartLine(null, 1m)]),
        });
        var cancel = new CancelWorkOrderCommandValidator().Validate(new CancelWorkOrderCommand { Reason = new(new string('x', 2001)) });
        var due = new ListDueMaintenancePlansQueryValidator().Validate(new ListDueMaintenancePlansQuery("soon"));
        var register = new GetAssetRegisterQueryValidator().Validate(new GetAssetRegisterQuery { Year = "1800", Format = "xls", PerPage = "500", LedgerType = "x", Jurisdiction = "DE", Locale = "es" });
        var noYear = new GetAssetRegisterQueryValidator().Validate(new GetAssetRegisterQuery());

        Assert.Equal(["condition_after_maintenance", "labor_cost", "parts_consumed"], completion.Errors.Select(f => f.PropertyName).Order(StringComparer.Ordinal));
        Assert.False(cancel.IsValid);
        Assert.False(due.IsValid);
        Assert.Equal(6, register.Errors.Count);
        Assert.Equal("year", Assert.Single(noYear.Errors).PropertyName);
    }

    [Fact]
    public void Flags_AreReadAsLaravelDoes()
    {
        Assert.True(QueryFlag.IsSet("on"));
        Assert.False(QueryFlag.IsSet("0"));
        Assert.False(QueryFlag.IsSet(null));
    }

    [Fact]
    public void Disposals_AreSharedByLedgerAndYear()
    {
        AssetDisposal[] disposals =
        [
            new() { DisposalDate = new DateOnly(2027, 2, 1), MetadataJson = /*lang=json,strict*/ """{"book_shares":{"tax":{"cost":"40.00","accumulated_depreciation":"10.00"}}}""", AssetCostAtDisposal = 50m, AccumulatedDepreciationAtDisposal = 20m },
            new() { DisposalDate = new DateOnly(2028, 2, 1), AssetCostAtDisposal = 5m, AccumulatedDepreciationAtDisposal = 1m, MetadataJson = "not json" },
        ];

        Assert.Equal(new Disposals(40m, 0m, 10m, 10m), Disposals.Of(disposals, AssetLedgers.Tax, 2027));
        Assert.Equal(new Disposals(50m, 5m, 20m, 20m), Disposals.Of(disposals, AssetLedgers.Statutory, 2027));
        Assert.Null(BookShareReader.Read(null, AssetLedgers.Tax));
        Assert.Null(BookShareReader.Read("{}", AssetLedgers.Tax));
    }

    [Fact]
    public void Register_AddsAmountsAndWritesCsv()
    {
        var one = new AssetRegisterAmounts(1m, 2m, 3m, 4m, 5m, 6m, 7m, 8m, 9m, 10m, 11m);

        var file = AssetRegisterCsvWriter.Write([new AssetRegisterRowDto { AssetNumber = "=AST", Name = "A \"B\"", CapitalizationDate = new DateOnly(2027, 1, 2) }], 2027, "statutory");
        var text = System.Text.Encoding.UTF8.GetString(file.Content.Span);

        Assert.Equal(new AssetRegisterAmounts(2m, 4m, 6m, 8m, 10m, 12m, 14m, 16m, 18m, 20m, 22m), one.Plus(one));
        Assert.Equal("asset-register-2027-statutory.csv", file.FileName);
        Assert.Contains("\"A \"\"B\"\"\"", text, StringComparison.Ordinal);
        Assert.Contains("2027-01-02", text, StringComparison.Ordinal);
    }
}
