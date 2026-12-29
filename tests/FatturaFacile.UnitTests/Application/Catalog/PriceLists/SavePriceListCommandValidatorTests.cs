// <copyright file="SavePriceListCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.ValueObjects;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Catalog.PriceLists;

public sealed class SavePriceListCommandValidatorTests
{
    private static readonly Guid Tenant = Guid.NewGuid();
    private static readonly DateTime Day = new(2026, 6, 15, 0, 0, 0, DateTimeKind.Utc);
    private readonly Guid _product = Guid.NewGuid();
    private readonly InMemoryRepository<PriceList> _lists = new();
    private readonly Mock<ITenantProvider> _tenants = new();
    private readonly Mock<IProductLookup> _products = new();
    private readonly Mock<ITranslator> _translator = new();

    public SavePriceListCommandValidatorTests()
    {
        _tenants.SetupGet(t => t.TenantId).Returns(Tenant);
        _products.Setup(p => p.ExistsAsync(_product, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        SetupTranslation(null);
    }

    [Fact]
    public async Task Create_ValidPayload_Passes() =>
        Assert.True((await Validate(Valid())).IsValid);

    [Fact]
    public async Task Create_EmptyPayload_RequiresNameAndCurrency() =>
        Assert.Equal(["currency", "name"], ErrorFields(await Validate(new SavePriceListCommand())));

    [Fact]
    public async Task Update_WithoutFields_Passes() =>
        Assert.True((await Validate(new SavePriceListCommand(Guid.NewGuid()))).IsValid);

    [Fact]
    public async Task Update_SuppliedBlankFields_Fail() =>
        Assert.Equal(
            ["currency", "name"],
            ErrorFields(await Validate(new SavePriceListCommand(Guid.NewGuid()) { Name = Set<string?>(null), Currency = Set<string?>(null) })));

    [Fact]
    public async Task Name_LengthIsLimited()
    {
        Assert.Equal(["name"], ErrorFields(await Validate(Valid() with { Name = Set<string?>(new string('n', 101)) })));
        Assert.True((await Validate(Valid() with { Name = Set<string?>(new string('n', 100)) })).IsValid);
    }

    [Fact]
    public async Task Name_MustBeUniquePerTenant()
    {
        var existing = new PriceList("Retail", "EUR");
        existing.AssignTenant(Tenant);
        _lists.Items.Add(existing);

        Assert.Equal(["name"], ErrorFields(await Validate(Valid())));
        Assert.True((await Validate(new SavePriceListCommand(existing.Id) { Name = Set<string?>("Retail") })).IsValid);
    }

    [Theory]
    [InlineData("EU")]
    [InlineData("EURO")]
    public async Task Currency_MustHaveThreeCharacters(string currency) =>
        Assert.Equal(["currency"], ErrorFields(await Validate(Valid() with { Currency = Set<string?>(currency) })));

    [Fact]
    public async Task ValidTo_NeedsAValidFromNotAfterIt()
    {
        Assert.True((await Validate(Valid() with { ValidFrom = Set<DateTime?>(Day), ValidTo = Set<DateTime?>(Day.AddHours(5)) })).IsValid);
        Assert.Equal(["valid_to"], ErrorFields(await Validate(Valid() with { ValidFrom = Set<DateTime?>(Day), ValidTo = Set<DateTime?>(Day.AddDays(-1)) })));
        Assert.Equal(["valid_to"], ErrorFields(await Validate(Valid() with { ValidTo = Set<DateTime?>(Day) })));
        Assert.True((await Validate(Valid() with { ValidFrom = Set<DateTime?>(Day), ValidTo = Set<DateTime?>(null) })).IsValid);
    }

    [Fact]
    public async Task Parent_MustExist()
    {
        var parent = new PriceList("Parent", "EUR");
        _lists.Items.Add(parent);

        Assert.True((await Validate(Valid() with { ParentPriceListId = Set<Guid?>(parent.Id) })).IsValid);
        Assert.Equal(["parent_price_list_id"], ErrorFields(await Validate(Valid() with { ParentPriceListId = Set<Guid?>(Guid.NewGuid()) })));
        Assert.True((await Validate(Valid() with { ParentPriceListId = Set<Guid?>(null) })).IsValid);
    }

    [Fact]
    public async Task Parent_CreatingALoop_IsRejectedWithTheFallbackMessage()
    {
        var list = new PriceList("List", "EUR");
        var child = new PriceList("Child", "EUR");
        child.SetParent(list.Id, null);
        _lists.Items.Add(list);
        _lists.Items.Add(child);

        var result = await Validate(new SavePriceListCommand(list.Id) { ParentPriceListId = Set<Guid?>(child.Id) });

        var error = Assert.Single(result.Errors);
        Assert.Equal("parent_price_list_id", error.PropertyName);
        Assert.Equal("The selected parent price list would create a loop.", error.ErrorMessage);
    }

    [Fact]
    public async Task Parent_CreatingALoop_UsesTheTranslatedMessage()
    {
        SetupTranslation("Loop!");
        var list = new PriceList("List", "EUR");
        var child = new PriceList("Child", "EUR");
        child.SetParent(list.Id, null);
        _lists.Items.Add(list);
        _lists.Items.Add(child);

        var result = await Validate(new SavePriceListCommand(list.Id) { ParentPriceListId = Set<Guid?>(child.Id) });

        Assert.Equal("Loop!", Assert.Single(result.Errors).ErrorMessage);
        _translator.Verify(
            t => t.TranslateAsync("catalog.validation.price_list_loop", null, null, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Parent_WithoutAnExistingList_SkipsTheLoopCheck()
    {
        var parent = new PriceList("Parent", "EUR");
        _lists.Items.Add(parent);

        var result = await Validate(Valid() with { ParentPriceListId = Set<Guid?>(parent.Id) });

        Assert.True(result.IsValid);
        _translator.Verify(
            t => t.TranslateAsync(It.IsAny<string>(), It.IsAny<LocaleCode?>(), It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Parent_WithoutALoop_PassesForAnExistingList()
    {
        var list = new PriceList("List", "EUR");
        var parent = new PriceList("Parent", "EUR");
        _lists.Items.Add(list);
        _lists.Items.Add(parent);

        Assert.True((await Validate(new SavePriceListCommand(list.Id) { ParentPriceListId = Set<Guid?>(parent.Id) })).IsValid);
    }

    [Theory]
    [InlineData(-100, true)]
    [InlineData(1000, true)]
    [InlineData(-100.5, false)]
    [InlineData(1000.5, false)]
    public async Task PriceAdjustmentPercent_MustBeInRange(double percent, bool valid)
    {
        var result = await Validate(Valid() with { PriceAdjustmentPercent = Set<decimal?>(Math.Round((decimal)percent, 8, MidpointRounding.ToEven)) });

        Assert.Equal(valid, result.IsValid);
    }

    [Fact]
    public async Task Code_LengthAndUniquenessAreChecked()
    {
        var existing = new PriceList("Other", "EUR");
        existing.AssignTenant(Tenant);
        existing.SetCode("RT");
        _lists.Items.Add(existing);

        Assert.Equal(["code"], ErrorFields(await Validate(Valid() with { Code = Set<string?>("RT") })));
        Assert.Equal(["code"], ErrorFields(await Validate(Valid() with { Code = Set<string?>(new string('c', 41)) })));
        Assert.True((await Validate(Valid() with { Code = Set<string?>("NEW") })).IsValid);
        Assert.True((await Validate(Valid() with { Code = Set<string?>(" ") })).IsValid);
        Assert.True((await Validate(new SavePriceListCommand(existing.Id) { Code = Set<string?>("RT") })).IsValid);
    }

    [Fact]
    public async Task Channel_MustBeKnownWhenSupplied()
    {
        Assert.True((await Validate(Valid() with { Channel = Set<string?>("B2B") })).IsValid);
        Assert.Equal(["channel"], ErrorFields(await Validate(Valid() with { Channel = Set<string?>("MARKET") })));
    }

    [Fact]
    public async Task RoundingMode_MustBeKnownWhenSupplied()
    {
        Assert.True((await Validate(Valid() with { RoundingMode = Set<string?>("SWISS_005") })).IsValid);
        Assert.Equal(["rounding_mode"], ErrorFields(await Validate(Valid() with { RoundingMode = Set<string?>("BANKERS") })));
    }

    [Theory]
    [InlineData(-1000, true)]
    [InlineData(1000, true)]
    [InlineData(-1001, false)]
    [InlineData(1001, false)]
    public async Task Priority_MustBeInRange(int priority, bool valid) =>
        Assert.Equal(valid, (await Validate(Valid() with { Priority = Set<int?>(priority) })).IsValid);

    [Fact]
    public async Task Items_ValidRowsPass()
    {
        var item = new PriceListItemInput(_product, 0m, 1m, 10m, "10+5", "ADDITIVE", Day, Day);

        Assert.True((await Validate(Valid() with { Items = Items(item, item with { DiscountCascade = null, DiscountMode = null, ValidFrom = null, ValidTo = null, MinQuantity = null, MaxQuantity = null }) })).IsValid);
    }

    [Fact]
    public async Task Items_MissingRequiredValues_AreReported()
    {
        var result = await Validate(Valid() with { Items = Items(new PriceListItemInput(null, null, null, null, null, null, null, null)) });

        Assert.Equal(["items.0.price", "items.0.product_id"], ErrorFields(result));
        Assert.Contains(result.Errors, e => e.ErrorMessage.Contains("required", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Items_UnknownProduct_IsRejected()
    {
        var result = await Validate(Valid() with { Items = Items(new PriceListItemInput(Guid.NewGuid(), 1m, null, null, null, null, null, null)) });

        Assert.Equal(["items.0.product_id"], ErrorFields(result));
    }

    [Fact]
    public async Task Items_InvalidValues_AreReportedWithTheirIndex()
    {
        var bad = new PriceListItemInput(_product, -1m, 0m, -1m, "10+", "OTHER", Day, Day.AddDays(-1));
        var longCascade = new PriceListItemInput(_product, 1m, null, null, new string('1', 121), null, null, Day);

        var result = await Validate(Valid() with { Items = Items(bad, longCascade) });

        Assert.Equal(
            [
                "items.0.discount_cascade",
                "items.0.discount_mode",
                "items.0.max_quantity",
                "items.0.min_quantity",
                "items.0.price",
                "items.0.valid_to",
                "items.1.discount_cascade",
                "items.1.valid_to",
            ],
            ErrorFields(result));
    }

    private static SavePriceListCommand Valid() =>
        new() { Name = Set<string?>("Retail"), Currency = Set<string?>("EUR") };

    private static Optional<IReadOnlyList<PriceListItemInput>?> Items(params PriceListItemInput[] rows) =>
        new(rows);

    private static Optional<T> Set<T>(T value) => new(value);

    private static string[] ErrorFields(FluentValidation.Results.ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private void SetupTranslation(string? text) =>
        _translator
            .Setup(t => t.TranslateAsync(It.IsAny<string>(), It.IsAny<LocaleCode?>(), It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(text);

    private Task<FluentValidation.Results.ValidationResult> Validate(SavePriceListCommand command) =>
        new SavePriceListCommandValidator(_lists, _tenants.Object, _products.Object, new PriceListLoopGuard(_lists), _translator.Object).ValidateAsync(command);
}
