// <copyright file="WidgetValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.BusinessIntelligence;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.UnitTests.BusinessIntelligence;

/// <summary>The validators of widgets, viewer choices and snapshots.</summary>
public sealed class WidgetValidatorTests
{
    /// <summary>A new widget needs a title and a type.</summary>
    [Fact]
    public void Create_NeedsTitleAndType()
    {
        var result = new CreateWidgetCommandValidator().Validate(new CreateWidgetCommand(Guid.NewGuid(), Input()));

        Assert.Equal(["title", "widget_type"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }

    /// <summary>Every sent property is checked.</summary>
    [Fact]
    public void Update_ChecksWhatWasSent()
    {
        var input = Input() with
        {
            Dataset = new Optional<string?>("Bad Key"),
            Spec = new Optional<JsonElement?>(Element("[1]")),
            Config = new Optional<JsonElement?>(Element(/*lang=json,strict*/ """{"drill_path":["a",5]}""")),
            Layout = new Optional<WidgetLayoutInput?>(new WidgetLayoutInput(12, -1, 0, 41)),
        };

        var fields = new UpdateWidgetCommandValidator().Validate(new UpdateWidgetCommand(Guid.NewGuid(), input)).Errors.ConvertAll(e => e.PropertyName);

        Assert.Equal(["config.drill_path.1", "dataset", "layout.h", "layout.w", "layout.x", "layout.y", "spec"], fields.Order(StringComparer.Ordinal));
        Assert.True(new UpdateWidgetCommandValidator().Validate(new UpdateWidgetCommand(Guid.NewGuid(), Input())).IsValid);
    }

    /// <summary>Viewer periods, filters and drill steps are checked under their own names.</summary>
    [Fact]
    public void View_UsesTheQueryNames()
    {
        var view = new BiViewRequest(Element(/*lang=json,strict*/ """{"period":{"preset":"never"},"filters":[{"operator":"eq"}]}"""), [new BiDrillStep(Dimension: null, "x")]);

        var fields = new BiViewRequestValidator().Validate(view).Errors.ConvertAll(e => e.PropertyName);

        Assert.Contains("period.preset", fields);
        Assert.Contains("filters.0.field", fields);
        Assert.Contains("drill.0.dimension", fields);
    }

    /// <summary>Snapshots name an existing kind of source.</summary>
    [Fact]
    public void Snapshots_NameTheirSource()
    {
        Assert.False(new CreateSnapshotCommandValidator().Validate(new CreateSnapshotCommand("measure", SourceId: null)).IsValid);
        Assert.True(new CreateSnapshotCommandValidator().Validate(new CreateSnapshotCommand("dashboard", Guid.NewGuid())).IsValid);
    }

    private static WidgetInput Input() => new(default, default, default, default, default, default, default, default);

    private static JsonElement Element(string json) => JsonSerializer.Deserialize<JsonElement>(json);
}
