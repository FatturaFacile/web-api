// <copyright file="BusinessIntelligenceValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BusinessIntelligence;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.UnitTests.BusinessIntelligence;

/// <summary>The validators of the business intelligence requests.</summary>
public sealed class BusinessIntelligenceValidatorTests
{
    /// <summary>A dashboard needs a name and a selectable visibility.</summary>
    [Fact]
    public void Create_ChecksNameAndVisibility()
    {
        var validator = new CreateDashboardCommandValidator();

        Assert.True(validator.Validate(new CreateDashboardCommand("Sales", null, "company", null)).IsValid);
        var result = validator.Validate(new CreateDashboardCommand(null, new string('a', 2001), "shared", null));
        Assert.Equal(["description", "name", "visibility"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }

    /// <summary>An update only checks what was sent.</summary>
    [Fact]
    public void Update_ChecksTheSentFields()
    {
        var validator = new UpdateDashboardCommandValidator();

        Assert.True(validator.Validate(new UpdateDashboardCommand(Guid.NewGuid(), default, default, default, default)).IsValid);
        var result = validator.Validate(new UpdateDashboardCommand(Guid.NewGuid(), new Optional<string?>(value: null), default, new Optional<string?>("x"), default));
        Assert.Equal(["name", "visibility"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }

    /// <summary>A layout has distinct widgets with complete rectangles.</summary>
    [Fact]
    public void Layout_ChecksEveryEntry()
    {
        var validator = new SaveDashboardLayoutCommandValidator();
        var id = Guid.NewGuid();

        Assert.True(validator.Validate(new SaveDashboardLayoutCommand(id, [new WidgetPlacement(id, 0, 0, 6, 4)])).IsValid);
        Assert.False(validator.Validate(new SaveDashboardLayoutCommand(id, null)).IsValid);
        Assert.False(validator.Validate(new SaveDashboardLayoutCommand(id, [new WidgetPlacement(id, 0, 0, 6, 4), new WidgetPlacement(id, 6, 0, 6, 4)])).IsValid);
        var result = validator.Validate(new SaveDashboardLayoutCommand(id, [new WidgetPlacement(null, 12, null, 13, 0)]));
        Assert.Equal(5, result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Count());
    }

    /// <summary>Shares and searches are checked.</summary>
    [Fact]
    public void SharesAndSearch_AreChecked()
    {
        var id = Guid.NewGuid();

        Assert.True(new SaveShareCommandValidator().Validate(new SaveShareCommand("dashboard", id, id, "edit")).IsValid);
        Assert.Equal(4, new SaveShareCommandValidator().Validate(new SaveShareCommand("report", null, null, "own")).Errors.Count);
        Assert.True(new ListSharesQueryValidator().Validate(new ListSharesQuery("saved_query", id)).IsValid);
        Assert.False(new ListSharesQueryValidator().Validate(new ListSharesQuery(null, null)).IsValid);
        Assert.False(new ListDashboardsQueryValidator().Validate(new ListDashboardsQuery(GridRequest.Default, new string('a', 101))).IsValid);
    }
}
