// <copyright file="RecognitionErrorsAndValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Reflection;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProjectManagement.Billing;
using FatturaFacile.Application.ProjectManagement.Closing;
using FatturaFacile.Application.ProjectManagement.Recognition;
using FatturaFacile.Application.ProjectManagement.Retainer;
using FatturaFacile.Application.ProjectManagement.Wip;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.ProjectManagement;

/// <summary>The rule violations and the validators of the retainer, recognition, valuation and closure routes.</summary>
public sealed class RecognitionErrorsAndValidatorsTests
{
    /// <summary>Every violation carries a stable code of the module and a message.</summary>
    [Fact]
    public void EveryRecognitionViolation_CarriesACode()
    {
        foreach (var factory in typeof(RecognitionErrors).GetMethods(BindingFlags.Public | BindingFlags.Static))
        {
            var arguments = factory.GetParameters().Select(_ => (object)"x").ToArray();
            var error = Assert.IsType<DomainException>(factory.Invoke(null, arguments), exactMatch: false);

            Assert.StartsWith("prj_", error.Code, StringComparison.Ordinal);
            Assert.False(string.IsNullOrWhiteSpace(error.Message));
        }
    }

    /// <summary>The closure errors name the project and list the blockers.</summary>
    [Fact]
    public void ClosingErrors_CarryTheirParameters()
    {
        var closed = ClosingErrors.AlreadyClosed("P-1", "closed");
        var blocked = ClosingErrors.Blocked(["first.", "second."]);

        Assert.Equal("prj_closure_already_closed", closed.Code);
        Assert.Contains("P-1", closed.Message, StringComparison.Ordinal);
        Assert.Equal(("prj_closure_blocked", "closure", "first. second."), (blocked.Code, blocked.Field, blocked.Message));
        Assert.Throws<ArgumentNullException>(() => ClosingErrors.Blocked(null!));
    }

    /// <summary>A top-up checks its limits.</summary>
    [Fact]
    public void TopUp_ChecksTheLimits()
    {
        var validator = new TopUpRetainerCommandValidator();

        var fields = Fields(validator.Validate(new TopUpRetainerCommand
        {
            Hours = new Optional<decimal?>(-1m),
            Amount = new Optional<decimal?>(1_000_000_000_000m),
            Note = new Optional<string?>(new string('x', 256)),
        }));

        Assert.Contains("hours", fields);
        Assert.Contains("amount", fields);
        Assert.Contains("note", fields);
        Assert.Empty(validator.Validate(new TopUpRetainerCommand { Hours = new Optional<decimal?>(10m) }).Errors);
    }

    /// <summary>A recognition needs its date and a percentage between 0 and 100.</summary>
    [Fact]
    public void Recognition_NeedsTheDate()
    {
        var validator = new CreateRevenueRecognitionCommandValidator();

        Assert.Contains("accounting_period_date", Fields(validator.Validate(new CreateRevenueRecognitionCommand())));
        Assert.Contains("override_completion_percentage", Fields(validator.Validate(new CreateRevenueRecognitionCommand { OverrideCompletionPercentage = new Optional<decimal?>(101m) })));
        Assert.Empty(validator.Validate(new CreateRevenueRecognitionCommand { AccountingPeriodDate = new Optional<DateOnly?>(new DateOnly(2026, 3, 31)) }).Errors);
    }

    /// <summary>A valuation needs the period end and a known method.</summary>
    [Fact]
    public void Valuation_NeedsThePeriodEnd()
    {
        var validator = new RunWipRecognitionCommandValidator();

        Assert.Contains("period_end_date", Fields(validator.Validate(new RunWipRecognitionCommand())));
        Assert.Contains("valuation_method", Fields(validator.Validate(new RunWipRecognitionCommand { PeriodEndDate = new Optional<DateOnly?>(new DateOnly(2026, 3, 31)), ValuationMethod = new Optional<string?>("guess") })));
        Assert.Empty(validator.Validate(new RunWipRecognitionCommand { PeriodEndDate = new Optional<DateOnly?>(new DateOnly(2026, 3, 31)), ValuationMethod = new Optional<string?>("milestone_progress") }).Errors);
    }

    /// <summary>The filters of the list of valuations are checked.</summary>
    [Fact]
    public void ValuationList_ChecksTheFilters()
    {
        var validator = new ListWipRunsQueryValidator();
        var grid = new GridRequest();

        Assert.Equal(
            ["period_end_date", "project_id"],
            Fields(validator.Validate(new ListWipRunsQuery { Grid = grid, PeriodEndDate = "31-03-2026", ProjectId = "nope" })).Order(StringComparer.Ordinal));
        Assert.Empty(validator.Validate(new ListWipRunsQuery { Grid = grid, PeriodEndDate = "2026-03-31", ProjectId = Guid.NewGuid().ToString() }).Errors);
        Assert.Empty(validator.Validate(new ListWipRunsQuery { Grid = grid }).Errors);
    }

    /// <summary>The reason of a closure is bounded.</summary>
    [Fact]
    public void Close_BoundsTheReason()
    {
        var validator = new CloseProjectCommandValidator();

        Assert.Contains("reason", Fields(validator.Validate(new CloseProjectCommand { Reason = new Optional<string?>(new string('x', 1001)) })));
        Assert.Empty(validator.Validate(new CloseProjectCommand()).Errors);
    }

    /// <summary>The billing of a project without contract needs the VAT rate.</summary>
    [Fact]
    public void ProjectBilling_NeedsTheTaxRate()
    {
        var milestone = new BillProjectMilestoneCommandValidator();
        var hours = new BillProjectTimeAndMaterialsCommandValidator();

        Assert.Contains("tax_rate", Fields(milestone.Validate(new BillProjectMilestoneCommand())));
        Assert.Contains("tax_rate", Fields(hours.Validate(new BillProjectTimeAndMaterialsCommand { TaxRate = new Optional<decimal?>(101m) })));
        Assert.Empty(milestone.Validate(new BillProjectMilestoneCommand { TaxRate = new Optional<decimal?>(22m) }).Errors);
        Assert.Empty(hours.Validate(new BillProjectTimeAndMaterialsCommand { TaxRate = new Optional<decimal?>(0m) }).Errors);
        Assert.Empty(new ConsumeRetainerCommandValidator().Validate(new ConsumeRetainerCommand()).Errors);
    }

    private static HashSet<string> Fields(FluentValidation.Results.ValidationResult result) => result.Errors.Select(e => e.PropertyName).ToHashSet(StringComparer.Ordinal);
}
