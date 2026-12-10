// <copyright file="SaveDashboardLayoutValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Dashboard;
using FatturaFacile.Application.Dashboard.Widgets;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.UnitTests.Application.Dashboard;

/// <summary>
/// The rules of a saved dashboard layout and of the requested widgets of the data query.
/// </summary>
public sealed class SaveDashboardLayoutValidatorTests
{
    private readonly Mock<IDashboardWidget> _widget = new();
    private readonly SaveDashboardLayoutCommandValidator _validator;
    private readonly GetDashboardDataQueryValidator _dataValidator;

    public SaveDashboardLayoutValidatorTests()
    {
        _ = _widget.Setup(w => w.Id).Returns("kpi");
        _ = _widget.Setup(w => w.ValidateSettings(It.IsAny<IReadOnlyDictionary<string, JsonElement>>()))
            .Returns((IReadOnlyDictionary<string, JsonElement> s) => SettingsErrors(s.ContainsKey("bad")));
        var registry = new WidgetRegistry([_widget.Object]);
        _validator = new SaveDashboardLayoutCommandValidator(registry);
        _dataValidator = new GetDashboardDataQueryValidator(registry);
    }

    [Fact]
    public void ValidLayout_Passes()
    {
        var command = Command(new WidgetPlacementInput("kpi", 0, 0, 6, 3, Settings: null));

        Assert.True(_validator.Validate(command).IsValid);
    }

    [Fact]
    public void MissingLayout_IsRefused()
    {
        var result = _validator.Validate(new SaveDashboardLayoutCommand());

        Assert.Contains(result.Errors, e => string.Equals(e.PropertyName, "widgets_layout", StringComparison.Ordinal));
    }

    [Fact]
    public void NullLayout_IsRefused()
    {
        var result = _validator.Validate(new SaveDashboardLayoutCommand { WidgetsLayout = new Optional<IReadOnlyList<WidgetPlacementInput>?>(value: null) });

        Assert.Contains(result.Errors, e => string.Equals(e.PropertyName, "widgets_layout", StringComparison.Ordinal));
    }

    [Fact]
    public void Name_MustBeAStringOfReasonableLength()
    {
        var nullName = new SaveDashboardLayoutCommand { Name = new Optional<string?>(value: null), WidgetsLayout = Layout() };
        var longName = new SaveDashboardLayoutCommand { Name = new Optional<string?>(new string('x', 101)), WidgetsLayout = Layout() };

        Assert.Contains(_validator.Validate(nullName).Errors, e => string.Equals(e.PropertyName, "name", StringComparison.Ordinal));
        Assert.Contains(_validator.Validate(longName).Errors, e => string.Equals(e.PropertyName, "name", StringComparison.Ordinal));
    }

    [Fact]
    public void TooManyWidgets_AreRefused()
    {
        var command = Command(new WidgetPlacementInput("kpi", 0, 0, 4, 3, null), new WidgetPlacementInput("kpi", 4, 0, 4, 3, null));

        var errors = _validator.Validate(command).Errors;

        Assert.Contains(errors, e => string.Equals(e.PropertyName, "widgets_layout", StringComparison.Ordinal));
        Assert.Contains(errors, e => string.Equals(e.PropertyName, "widgets_layout.1.widget_id", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(null, "widgets_layout.0.widget_id")]
    [InlineData("", "widgets_layout.0.widget_id")]
    [InlineData("ghost", "widgets_layout.0.widget_id")]
    public void WidgetId_MustExist(string? id, string property)
    {
        var result = _validator.Validate(Command(new WidgetPlacementInput(id, 0, 0, 4, 3, null)));

        Assert.Contains(result.Errors, e => string.Equals(e.PropertyName, property, StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(null, 0, 4, 3, "x")]
    [InlineData(-1, 0, 4, 3, "x")]
    [InlineData(12, 0, 4, 3, "x")]
    [InlineData(0, -1, 4, 3, "y")]
    [InlineData(0, 1001, 4, 3, "y")]
    [InlineData(0, 0, 0, 3, "w")]
    [InlineData(0, 0, 13, 3, "w")]
    [InlineData(0, 0, 4, 0, "h")]
    [InlineData(0, 0, 4, 51, "h")]
    [InlineData(0, 0, null, 3, "w")]
    [InlineData(0, 0, 4, null, "h")]
    [InlineData(0, null, 4, 3, "y")]
    public void Position_MustFitTheGrid(int? x, int? y, int? w, int? h, string field)
    {
        var result = _validator.Validate(Command(new WidgetPlacementInput("kpi", x, y, w, h, null)));

        Assert.Contains(result.Errors, e => string.Equals(e.PropertyName, $"widgets_layout.0.{field}", StringComparison.Ordinal));
    }

    [Fact]
    public void WidgetThatOverflowsTheRightEdge_IsRefused()
    {
        var result = _validator.Validate(Command(new WidgetPlacementInput("kpi", 8, 0, 6, 3, null)));

        Assert.Contains(result.Errors, e => string.Equals(e.PropertyName, "widgets_layout.0.w", StringComparison.Ordinal));
    }

    [Fact]
    public void Settings_AreCheckedByTheWidget()
    {
        var settings = new Dictionary<string, JsonElement>(StringComparer.Ordinal) { ["bad"] = JsonSerializer.SerializeToElement(1) };

        var result = _validator.Validate(Command(new WidgetPlacementInput("kpi", 0, 0, 4, 3, settings)));

        Assert.Contains(result.Errors, e => string.Equals(e.PropertyName, "widgets_layout.0.settings.bad", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData("", true)]
    [InlineData("kpi", true)]
    [InlineData("kpi, kpi", true)]
    [InlineData("ghost", false)]
    [InlineData("kpi,ghost", false)]
    public void DataQuery_OnlyAcceptsKnownWidgets(string? widgets, bool valid) =>
        Assert.Equal(valid, _dataValidator.Validate(new GetDashboardDataQuery(widgets)).IsValid);

    [Fact]
    public void DataQuery_SplitsTheRequestedIdentifiers() =>
        Assert.Equal(["a", "b"], new GetDashboardDataQuery(" a, ,b ").RequestedIds());

    private static Dictionary<string, string> SettingsErrors(bool bad)
    {
        Dictionary<string, string> errors = [];
        if (bad)
        {
            errors["bad"] = "nope";
        }

        return errors;
    }

    private static Optional<IReadOnlyList<WidgetPlacementInput>?> Layout(params WidgetPlacementInput[] placements) =>
        new(placements);

    private static SaveDashboardLayoutCommand Command(params WidgetPlacementInput[] placements) =>
        new() { WidgetsLayout = Layout(placements) };
}
