// <copyright file="NumberingSeriesValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.NumberingSeries;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Sales.NumberingSeries;

public sealed class NumberingSeriesValidatorsTests
{
    private readonly InMemoryRepository<DocumentSequence> _series = new();
    private readonly Mock<ITenantProvider> _tenants = new();
    private readonly Guid _tenantId = Guid.NewGuid();

    public NumberingSeriesValidatorsTests()
    {
        _tenants.SetupGet(t => t.TenantId).Returns(_tenantId);
    }

    [Fact]
    public async Task Create_WithTheRequiredFields_IsValid() =>
        Assert.True((await Validate(ValidCreate())).IsValid);

    [Fact]
    public async Task Create_WithoutFields_ReportsTheRequiredOnes() =>
        Assert.Equal(["document_type", "fiscal_year"], Fields(await Validate(new CreateNumberingSeriesCommand())));

    [Fact]
    public async Task Create_RefusesAnUnknownDocumentType() =>
        Assert.Contains("document_type", Fields(await Validate(ValidCreate() with { DocumentType = Set<string?>("bogus") })));

    [Theory]
    [InlineData(1999)]
    [InlineData(2101)]
    public async Task Create_RefusesAFiscalYearOutOfRange(int year) =>
        Assert.Contains("fiscal_year", Fields(await Validate(ValidCreate() with { FiscalYear = Set<int?>(year) })));

    [Fact]
    public async Task Create_RefusesASeriesThatAlreadyExistsForTheTenant()
    {
        var existing = new DocumentSequence(DocumentTypes.Invoice, 2026, "INV-", 4);
        existing.AssignTenant(_tenantId);
        _series.Items.Add(existing);
        var foreign = new DocumentSequence(DocumentTypes.Quote, 2026, "QT-", 4);
        foreign.AssignTenant(Guid.NewGuid());
        _series.Items.Add(foreign);

        Assert.Contains("fiscal_year", Fields(await Validate(ValidCreate())));
        Assert.DoesNotContain("fiscal_year", Fields(await Validate(ValidCreate() with { DocumentType = Set<string?>(DocumentTypes.Quote) })));
    }

    [Theory]
    [InlineData("bad prefix")]
    [InlineData("WAY-TOO-LONG-PREFIX-123")]
    public async Task Create_RefusesAMalformedPrefix(string prefix) =>
        Assert.Contains("prefix", Fields(await Validate(ValidCreate() with { Prefix = Set<string?>(prefix) })));

    [Fact]
    public async Task Create_AcceptsABlankPrefix() =>
        Assert.DoesNotContain("prefix", Fields(await Validate(ValidCreate() with { Prefix = Set<string?>(" ") })));

    [Fact]
    public async Task Create_ChecksThePaddingAndTheNextNumber()
    {
        Assert.Contains("padding", Fields(await Validate(ValidCreate() with { Padding = Set<int?>(11) })));
        Assert.Contains("next_number", Fields(await Validate(ValidCreate() with { NextNumber = Set<int?>(0) })));
        Assert.True((await Validate(ValidCreate() with { Padding = Set<int?>(10), NextNumber = Set<int?>(999_999_999) })).IsValid);
    }

    [Fact]
    public async Task Update_WithoutFields_IsValid() =>
        Assert.True((await new UpdateNumberingSeriesCommandValidator().ValidateAsync(new UpdateNumberingSeriesCommand(Guid.NewGuid()))).IsValid);

    [Fact]
    public async Task Update_ChecksEverySuppliedField()
    {
        var validator = new UpdateNumberingSeriesCommandValidator();
        var bad = new UpdateNumberingSeriesCommand(Guid.NewGuid())
        {
            Prefix = Set<string?>(null),
            Padding = Set<int?>(0),
            NextNumber = Set<int?>(0),
        };
        var typeErrors = new UpdateNumberingSeriesCommand(Guid.NewGuid())
        {
            Padding = Set<int?>(null),
            NextNumber = Set<int?>(null),
        };

        Assert.Equal(["next_number", "padding", "prefix"], Fields(await validator.ValidateAsync(bad)));
        Assert.Equal(["next_number", "padding"], Fields(await validator.ValidateAsync(typeErrors)));
        Assert.True((await validator.ValidateAsync(new UpdateNumberingSeriesCommand(Guid.NewGuid()) { Prefix = Set<string?>("A-"), Padding = Set<int?>(3), NextNumber = Set<int?>(9) })).IsValid);
    }

    [Fact]
    public async Task List_ChecksTheFilters()
    {
        var validator = new ListNumberingSeriesQueryValidator();

        Assert.True((await validator.ValidateAsync(new ListNumberingSeriesQuery(GridRequest.Default))).IsValid);
        Assert.True((await validator.ValidateAsync(new ListNumberingSeriesQuery(GridRequest.Default, "invoice", "2026"))).IsValid);
        Assert.Contains("fiscal_year", Fields(await validator.ValidateAsync(new ListNumberingSeriesQuery(GridRequest.Default, FiscalYear: "abc"))));
        Assert.Contains("fiscal_year", Fields(await validator.ValidateAsync(new ListNumberingSeriesQuery(GridRequest.Default, FiscalYear: "1999"))));
        Assert.Contains("document_type", Fields(await validator.ValidateAsync(new ListNumberingSeriesQuery(GridRequest.Default, new string('t', 51)))));
    }

    [Theory]
    [InlineData("INV-", true)]
    [InlineData("FT/2026_a.b", true)]
    [InlineData("", false)]
    [InlineData("a b", false)]
    [InlineData(null, false)]
    public void IsValidPrefix_AcceptsLettersDigitsAndSeparators(string? prefix, bool expected) =>
        Assert.Equal(expected, NumberingSeriesRules.IsValidPrefix(prefix));

    private static Optional<T> Set<T>(T value) => new(value);

    private static CreateNumberingSeriesCommand ValidCreate() => new()
    {
        DocumentType = Set<string?>(DocumentTypes.Invoice),
        FiscalYear = Set<int?>(2026),
    };

    private static List<string> Fields(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private Task<ValidationResult> Validate(CreateNumberingSeriesCommand command) =>
        new CreateNumberingSeriesCommandValidator(_series, _tenants.Object).ValidateAsync(command);
}
