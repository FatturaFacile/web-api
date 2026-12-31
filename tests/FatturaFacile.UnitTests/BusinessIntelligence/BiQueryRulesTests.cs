// <copyright file="BiQueryRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Analytics.Semantic;
using FatturaFacile.Application.BusinessIntelligence;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.BusinessIntelligence;

/// <summary>The formulas, validators and small rules of the explorer.</summary>
public sealed class BiQueryRulesTests
{
    private static readonly SemanticDataset Dataset = new(
        "demo",
        "Demo",
        "Demo",
        "invoicing",
        PeriodDimension: null,
        [new("name", "Name")],
        [new("amount", "Amount", MeasureUnits.Currency), new("cost", "Cost", MeasureUnits.Currency)]);

    /// <summary>A formula names measures of the dataset and nothing else.</summary>
    [Fact]
    public void Formulas_AreCheckedAgainstTheDataset()
    {
        BiFormulas.Validate("ROUND((amount - cost) / amount * 100, 1)", Dataset);

        Assert.True(BiFormulas.IsReadable("amount + cost", Dataset));
        Assert.False(BiFormulas.IsReadable("amount + secret", Dataset));
        Assert.Null(BiFormulas.References("amount; --"));
        foreach (var formula in new[] { "1 + 2", "EXEC(amount)", "amount +", "name.amount" })
        {
            _ = Assert.Throws<FieldRuleViolationException>(() => BiFormulas.Validate(formula, Dataset));
        }

        _ = Assert.Throws<FieldRuleViolationException>(() => BiFormulas.Validate("secret", Dataset));
    }

    /// <summary>A snapshot is due one period ahead.</summary>
    [Fact]
    public void Snapshots_AreDueOnePeriodAhead()
    {
        var today = new DateOnly(2026, 1, 31);

        Assert.Equal(new DateOnly(2026, 2, 1), SnapshotSchedule.Next("daily", today));
        Assert.Equal(new DateOnly(2026, 2, 7), SnapshotSchedule.Next("weekly", today));
        Assert.Equal(new DateOnly(2026, 2, 28), SnapshotSchedule.Next("monthly", today));
        Assert.Null(SnapshotSchedule.Next(null, today));
    }

    /// <summary>A stored query is read back as it was sent.</summary>
    [Fact]
    public void SavedQuery_ReadsItsContent()
    {
        var query = new BiSavedQuery { Dataset = "demo", SpecJson = /*lang=json,strict*/ """{"measures":["amount"]}""", CalculatedMeasuresJson = """["margin"]""", PivotJson = /*lang=json,strict*/ """{"rows":["name"]}""" };

        var read = SavedQueryContent.Read(query);
        var bare = SavedQueryContent.Read(new BiSavedQuery { Dataset = "demo" });

        Assert.Equal("demo", read.Dataset);
        Assert.Equal("amount", read.Spec!.Value.GetProperty("measures")[0].GetString());
        Assert.Equal(["margin"], read.CalculatedMeasures!);
        Assert.Equal("name", read.Pivot!.Value.GetProperty("rows")[0].GetString());
        Assert.Empty(bare.CalculatedMeasures!);
        Assert.Null(bare.Pivot);
    }

    /// <summary>Calculated measures are checked on creation and on change.</summary>
    [Fact]
    public void MeasureValidators_CheckTheFields()
    {
        var create = new CreateCalculatedMeasureCommandValidator();
        var update = new UpdateCalculatedMeasureCommandValidator();

        Assert.True(create.Validate(new CreateCalculatedMeasureCommand("sales", "margin", "Margin", "a", "percent", 6)).IsValid);
        Assert.Equal(6, create.Validate(new CreateCalculatedMeasureCommand(null, "Bad Key", null, null, "litres", 7)).Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Count());
        Assert.True(update.Validate(new UpdateCalculatedMeasureCommand(Guid.NewGuid(), default, default, default, default)).IsValid);
        var result = update.Validate(new UpdateCalculatedMeasureCommand(Guid.NewGuid(), new Optional<string?>(value: null), new Optional<string?>(value: null), new Optional<string?>(value: null), new Optional<int?>(value: null)));
        Assert.Equal(["formula", "label", "scale", "unit"], result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal));
    }

    /// <summary>Saved queries and explorer requests are checked.</summary>
    [Fact]
    public void QueryValidators_CheckTheShape()
    {
        var spec = JsonSerializer.SerializeToElement(new { measures = new[] { "amount" } });
        var keys = Enumerable.Range(0, 9).Select(i => "m" + i.ToString(System.Globalization.CultureInfo.InvariantCulture)).ToArray();

        Assert.True(new CreateSavedQueryCommandValidator().Validate(new CreateSavedQueryCommand("Q", null, "sales", spec, null, null, "company", "daily")).IsValid);
        Assert.Equal(6, new CreateSavedQueryCommandValidator().Validate(new CreateSavedQueryCommand(null, null, null, null, keys, null, "shared", "hourly")).Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Count());
        Assert.True(new UpdateSavedQueryCommandValidator().Validate(new UpdateSavedQueryCommand(Guid.NewGuid(), default, default, default, default, default, default, default, default)).IsValid);
        Assert.True(new RunExplorerQueryValidator().Validate(new RunExplorerQuery("sales", spec, null, null)).IsValid);
        Assert.False(new RunExplorerQueryValidator().Validate(new RunExplorerQuery("Sales!", null, keys, null)).IsValid);
    }
}
