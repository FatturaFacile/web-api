// <copyright file="SaveRequisitionCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class SaveRequisitionCommandValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Validate_AValidV1CreationPasses() =>
        Assert.Empty(await _harness.ValidateAsync(Create()));

    [Fact]
    public async Task Validate_ACreationWithoutLinesIsRefused()
    {
        var errors = await _harness.ValidateAsync(new SaveRequisitionCommand());

        Assert.Equal(["lines"], errors.Keys);
    }

    [Fact]
    public async Task Validate_AnEmptyListOfLinesIsRefused()
    {
        var errors = await _harness.ValidateAsync(new SaveRequisitionCommand { Lines = Lines() });

        Assert.Equal("The lines field must have at least 1 items.", Assert.Single(errors["lines"]));
    }

    [Fact]
    public async Task Validate_AnUpdateWithoutLinesPasses_ButSentLinesAreChecked()
    {
        var without = await _harness.ValidateAsync(new SaveRequisitionCommand(Guid.NewGuid()));
        var sentEmpty = await _harness.ValidateAsync(new SaveRequisitionCommand(Guid.NewGuid()) { Lines = Lines() });

        Assert.Empty(without);
        Assert.Contains("lines", sentEmpty.Keys);
    }

    [Theory]
    [InlineData("low", false, true)]
    [InlineData("critical", false, true)]
    [InlineData("emergency", false, false)]
    [InlineData("medium", false, false)]
    [InlineData("emergency", true, true)]
    [InlineData("medium", true, true)]
    [InlineData("critical", true, false)]
    public async Task Validate_TheUrgencyDependsOnTheVocabulary(string urgency, bool legacy, bool valid)
    {
        var command = Create(legacy) with { Urgency = new Optional<string?>(urgency) };

        var errors = await _harness.ValidateAsync(command);

        Assert.Equal(valid, !errors.ContainsKey("urgency"));
    }

    [Fact]
    public async Task Validate_ALegacyCreationNeedsAnUrgency()
    {
        var errors = await _harness.ValidateAsync(Create(legacy: true));

        Assert.Contains("urgency", errors.Keys);
    }

    [Theory]
    [InlineData("CHF", false, true)]
    [InlineData("eur", false, true)]
    [InlineData("USD", false, false)]
    [InlineData("USD", true, true)]
    [InlineData("US", true, false)]
    public async Task Validate_TheCurrencyDependsOnTheVocabulary(string currency, bool legacy, bool valid)
    {
        var command = Create(legacy) with { Currency = new Optional<string?>(currency), Urgency = new Optional<string?>("low") };

        var errors = await _harness.ValidateAsync(command);

        Assert.Equal(valid, !errors.ContainsKey("currency"));
    }

    [Fact]
    public async Task Validate_ALegacyCreationNeedsADeliveryDateFromTodayOn()
    {
        var missing = await _harness.ValidateAsync(Create(legacy: true) with { Urgency = new Optional<string?>("low") });
        var past = await _harness.ValidateAsync(Create(legacy: true) with { Urgency = new Optional<string?>("low"), RequestedDeliveryDate = new Optional<DateOnly?>(new DateOnly(2026, 11, 30)) });
        var today = await _harness.ValidateAsync(Create(legacy: true) with { Urgency = new Optional<string?>("low"), RequestedDeliveryDate = new Optional<DateOnly?>(new DateOnly(2026, 12, 1)) });

        Assert.Contains("required_by_date", missing.Keys);
        Assert.Contains("required_by_date", past.Keys);
        Assert.Empty(today);
    }

    [Fact]
    public async Task Validate_TheTextFieldsHaveALengthLimit()
    {
        var command = Create() with
        {
            Title = new Optional<string?>(new string('t', 256)),
            EconomicJustification = new Optional<string?>(new string('j', 5001)),
            Notes = new Optional<string?>(new string('n', 5001)),
        };

        var errors = await _harness.ValidateAsync(command);

        Assert.Equal(["economic_justification", "notes", "title"], errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Validate_EveryLineIsChecked()
    {
        var bad = new RequisitionLineInput("service", null, null, null, null, 0m, null, -1m, null, null);
        var catalogWithoutItem = new RequisitionLineInput("catalog_item", null, null, null, "Described", 1m, null, 1m, null, null);

        var errors = await _harness.ValidateAsync(new SaveRequisitionCommand { Lines = Lines(RequisitionFixtures.LineInput(), bad, catalogWithoutItem) });

        Assert.Equal(
            ["lines.1.description", "lines.1.estimated_unit_price", "lines.1.item_type", "lines.1.quantity", "lines.2.catalog_item_id"],
            errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Validate_ACatalogItemNeedsNoDescriptionOnTheV1Routes()
    {
        var line = new RequisitionLineInput(null, Guid.NewGuid(), null, null, null, 1m, null, null, null, null);

        var errors = await _harness.ValidateAsync(new SaveRequisitionCommand { Lines = Lines(line) });

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Validate_TheLegacyLinesNeedDescriptionPriceAndUnit()
    {
        var line = new RequisitionLineInput(null, Guid.NewGuid(), null, null, null, 0m, null, null, null, null);
        var command = new SaveRequisitionCommand(Legacy: true)
        {
            Urgency = new Optional<string?>("low"),
            RequestedDeliveryDate = new Optional<DateOnly?>(new DateOnly(2026, 12, 5)),
            Lines = Lines(line),
        };

        var errors = await _harness.ValidateAsync(command);

        Assert.Equal(
            ["lines.0.description", "lines.0.estimated_unit_price", "lines.0.quantity_requested", "lines.0.uom"],
            errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Validate_RefusesAProjectOfTheHeaderOrOfALineThatTheCompanyDoesNotHave()
    {
        var known = _harness.Projects.Add("P-1");
        _harness.Projects.AcceptAll = false;
        var line = RequisitionFixtures.LineInput() with { UnitOfMeasure = "PCS" };
        var command = new SaveRequisitionCommand
        {
            ProjectId = new Optional<Guid?>(Guid.NewGuid()),
            Lines = Lines(line with { ProjectId = known }, line with { ProjectId = Guid.NewGuid() }),
        };

        var errors = await _harness.ValidateAsync(command);
        var accepted = await _harness.ValidateAsync(new SaveRequisitionCommand { ProjectId = new Optional<Guid?>(known), Lines = Lines(line with { ProjectId = known }) });

        Assert.Equal(["lines.1.project_id", "project_id"], errors.Keys.Order(StringComparer.Ordinal));
        Assert.Empty(accepted);
    }

    private static SaveRequisitionCommand Create(bool legacy = false) =>
        new(Legacy: legacy)
        {
            Lines = Lines(RequisitionFixtures.LineInput() with { UnitOfMeasure = "PCS" }),
        };

    private static Optional<IReadOnlyList<RequisitionLineInput>?> Lines(params RequisitionLineInput[] inputs) => new(inputs);
}
