// <copyright file="SavePaymentTermCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Catalog.PaymentTerms;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Catalog.PaymentTerms;

public sealed class SavePaymentTermCommandValidatorTests
{
    private static readonly Guid Tenant = Guid.NewGuid();
    private readonly InMemoryRepository<PaymentTerm> _terms = new();
    private readonly Mock<ITenantProvider> _tenants = new();

    public SavePaymentTermCommandValidatorTests()
    {
        _tenants.SetupGet(t => t.TenantId).Returns(Tenant);
    }

    [Fact]
    public async Task Create_ValidPayload_Passes() =>
        Assert.True((await Validate(Valid())).IsValid);

    [Fact]
    public async Task Create_EmptyPayload_RequiresCodeAndName() =>
        Assert.Equal(["code", "name"], ErrorFields(await Validate(new SavePaymentTermCommand())));

    [Fact]
    public async Task Update_WithoutFields_Passes() =>
        Assert.True((await Validate(new SavePaymentTermCommand(Guid.NewGuid()))).IsValid);

    [Fact]
    public async Task Update_SuppliedBlankFields_Fail() =>
        Assert.Equal(
            ["code", "name"],
            ErrorFields(await Validate(new SavePaymentTermCommand(Guid.NewGuid()) { Code = Set<string?>(null), Name = Set<string?>(" ") })));

    [Fact]
    public async Task Lengths_AreLimited()
    {
        Assert.Equal(
            ["code", "name"],
            ErrorFields(await Validate(Valid() with { Code = Set<string?>(new string('c', 21)), Name = Set<string?>(new string('n', 101)) })));
        Assert.True((await Validate(Valid() with { Code = Set<string?>(new string('c', 20)), Name = Set<string?>(new string('n', 100)) })).IsValid);
    }

    [Fact]
    public async Task Code_MustBeUniquePerTenant()
    {
        var existing = new PaymentTerm("30DF", "Thirty");
        existing.AssignTenant(Tenant);
        _terms.Items.Add(existing);

        Assert.Equal(["code"], ErrorFields(await Validate(Valid())));
        Assert.True((await Validate(new SavePaymentTermCommand(existing.Id) { Code = Set<string?>("30DF") })).IsValid);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(365, true)]
    [InlineData(-1, false)]
    [InlineData(366, false)]
    public async Task Days_MustBeInRange(int days, bool valid) =>
        Assert.Equal(valid, (await Validate(Valid() with { Days = Set<int?>(days) })).IsValid);

    [Fact]
    public async Task Days_NullIsAccepted() =>
        Assert.True((await Validate(Valid() with { Days = Set<int?>(null) })).IsValid);

    [Fact]
    public async Task Discount_BothValuesValid_Passes() =>
        Assert.True((await Validate(Valid() with { DiscountPercent = Set<decimal?>(100m), DiscountDays = Set<int?>(0) })).IsValid);

    [Fact]
    public async Task Discount_DaysWithoutPercent_Fails() =>
        Assert.Equal(["discount_percent"], ErrorFields(await Validate(Valid() with { DiscountDays = Set<int?>(5) })));

    [Fact]
    public async Task Discount_PercentWithoutDays_Fails() =>
        Assert.Equal(["discount_days"], ErrorFields(await Validate(Valid() with { DiscountPercent = Set<decimal?>(5m) })));

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(100.5)]
    public async Task Discount_PercentOutOfRange_Fails(double percent) =>
        Assert.Equal(["discount_percent"], ErrorFields(await Validate(Valid() with { DiscountPercent = Set<decimal?>(Math.Round((decimal)percent, 8, MidpointRounding.ToEven)), DiscountDays = Set<int?>(1) })));

    [Fact]
    public async Task Discount_NegativeDays_Fails() =>
        Assert.Equal(["discount_days"], ErrorFields(await Validate(Valid() with { DiscountPercent = Set<decimal?>(5m), DiscountDays = Set<int?>(-1) })));

    [Fact]
    public async Task SdiTermsCode_MustBeKnownWhenSupplied()
    {
        Assert.True((await Validate(Valid() with { SdiTermsCode = Set<string?>("TP01") })).IsValid);
        Assert.Equal(["sdi_terms_code"], ErrorFields(await Validate(Valid() with { SdiTermsCode = Set<string?>("TP09") })));
        Assert.True((await Validate(Valid() with { SdiTermsCode = Set<string?>(null) })).IsValid);
    }

    [Fact]
    public async Task Installments_ValidRowsPass() =>
        Assert.True((await Validate(Valid() with { Installments = Installments(new PaymentTermInstallmentInput(50m, 30), new PaymentTermInstallmentInput(100m, 365)) })).IsValid);

    [Fact]
    public async Task Installments_MissingValues_AreRequired()
    {
        var result = await Validate(Valid() with { Installments = Installments(new PaymentTermInstallmentInput(null, null)) });

        Assert.Equal(["installments.0.days", "installments.0.percent"], ErrorFields(result));
    }

    [Fact]
    public async Task Installments_ValuesOutOfRange_AreRejected()
    {
        var result = await Validate(Valid() with
        {
            Installments = Installments(
                new PaymentTermInstallmentInput(0m, -1),
                new PaymentTermInstallmentInput(101m, 366)),
        });

        Assert.Equal(
            ["installments.0.days", "installments.0.percent", "installments.1.days", "installments.1.percent"],
            ErrorFields(result));
    }

    private static SavePaymentTermCommand Valid() =>
        new() { Code = Set<string?>("30DF"), Name = Set<string?>("Thirty") };

    private static Optional<IReadOnlyList<PaymentTermInstallmentInput>?> Installments(params PaymentTermInstallmentInput[] inputs) =>
        new(inputs);

    private static Optional<T> Set<T>(T value) => new(value);

    private static string[] ErrorFields(FluentValidation.Results.ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private Task<FluentValidation.Results.ValidationResult> Validate(SavePaymentTermCommand command) =>
        new SavePaymentTermCommandValidator(_terms, _tenants.Object).ValidateAsync(command);
}
