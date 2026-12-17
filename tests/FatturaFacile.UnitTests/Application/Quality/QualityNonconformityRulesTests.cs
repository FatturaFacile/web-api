// <copyright file="QualityNonconformityRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Quality;

/// <summary>The workflow, the form rules, the field writer and the filters of the non-conformities.</summary>
public sealed class QualityNonconformityRulesTests
{
    private static readonly DateOnly Today = new(2026, 6, 1);

    [Theory]
    [InlineData("open", 3)]
    [InlineData("investigating", 3)]
    [InlineData("containment", 2)]
    [InlineData("rca_in_progress", 2)]
    [InlineData("capa_in_progress", 2)]
    [InlineData("verification", 1)]
    [InlineData("closed", 0)]
    public void Transitions_AreLimitedByTheStatus(string from, int count) =>
        Assert.Equal(count, QualityVocabulary.TransitionsFrom(from).Count);

    [Fact]
    public void Creation_RequiresTheTitle_AndChecksTheValues()
    {
        var failures = new List<ValidationFailure>();

        NonconformityRules.Check(
            failures,
            new CreateNonconformityCommand
            {
                Severity = new Optional<string?>("huge"),
                AffectedQuantity = new Optional<decimal?>(-1m),
                CostCurrency = new Optional<string?>("E"),
            },
            creating: true);

        Assert.Equal(["title", "severity", "affected_quantity", "cost_currency"], failures.Select(f => f.PropertyName));
    }

    [Fact]
    public void Change_AllowsAbsentFields_ButRefusesNullRequiredOnes()
    {
        var absent = new List<ValidationFailure>();
        var nulls = new List<ValidationFailure>();

        NonconformityRules.Check(absent, new UpdateNonconformityCommand(), creating: false);
        NonconformityRules.Check(
            nulls,
            new UpdateNonconformityCommand { Title = new Optional<string?>(value: null), Priority = new Optional<string?>(value: null) },
            creating: false);

        Assert.Empty(absent);
        Assert.Equal(["title", "priority"], nulls.Select(f => f.PropertyName));
    }

    [Fact]
    public void Changes_WriteOnlyTheSentFields_Rounded()
    {
        var record = new QualityNonconformity { Title = "Old", Department = "Kept" };

        var sent = NonconformityChanges.Apply(
            record,
            new UpdateNonconformityCommand
            {
                Title = new Optional<string?>("New"),
                BlockedQuantity = new Optional<decimal?>(1.23456m),
                NonQualityCost = new Optional<decimal?>(value: null),
                CostCurrency = new Optional<string?>("chf"),
            });

        Assert.Equal(["title", "blocked_quantity", "non_quality_cost", "cost_currency"], sent);
        Assert.Equal("New", record.Title);
        Assert.Equal("Kept", record.Department);
        Assert.Equal(1.235m, record.BlockedQuantity);
        Assert.Null(record.NonQualityCost);
        Assert.Equal("CHF", record.CostCurrency);
    }

    [Fact]
    public void Selection_AppliesEveryFilter()
    {
        var owner = Guid.NewGuid();
        var records = new[]
        {
            Record("NC-2026-0001", "Alpha", "open", new DateOnly(2026, 1, 10), Today.AddDays(-1), owner, "LOT-A"),
            Record("NC-2026-0002", "Beta", "closed", new DateOnly(2026, 2, 10), Today.AddDays(-1), owner: null, lot: null),
            Record("NC-2026-0003", "Gamma", "open", new DateOnly(2026, 3, 10), Today.AddDays(1), owner: null, lot: null),
        }.AsQueryable();

        int Count(NonconformityFilters filters) => NonconformitySelection.Apply(records, filters, Today).Count();

        Assert.Equal(3, Count(new NonconformityFilters()));
        Assert.Equal(1, Count(new NonconformityFilters { Status = "closed" }));
        Assert.Equal(3, Count(new NonconformityFilters { Source = "internal", Severity = "minor", Priority = "medium" }));
        Assert.Equal(1, Count(new NonconformityFilters { OwnerId = owner.ToString() }));
        Assert.Equal(0, Count(new NonconformityFilters { OwnerId = "nobody" }));
        Assert.Equal(1, Count(new NonconformityFilters { From = "2026-02-01", To = "2026-02-28" }));
        Assert.Equal(3, Count(new NonconformityFilters { From = "not-a-day" }));
        Assert.Equal(1, Count(new NonconformityFilters { Overdue = true }));
        Assert.Equal(2, Count(new NonconformityFilters { Open = true }));
        Assert.Equal(1, Count(new NonconformityFilters { Search = " lot-a " }));
        Assert.Equal(1, Count(new NonconformityFilters { Search = "GAMMA" }));
    }

    private static QualityNonconformity Record(string number, string title, string status, DateOnly detected, DateOnly due, Guid? owner, string? lot) => new()
    {
        Number = number,
        Title = title,
        Source = "internal",
        Status = status,
        DetectedAt = detected,
        DueDate = due,
        OwnerId = owner,
        LotNumber = lot,
    };
}
