// <copyright file="OverrideDropshipmentVatSchemeCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Dropshipments;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class OverrideDropshipmentVatSchemeCommandValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Theory]
    [InlineData(DropshipVatSchemes.Domestic)]
    [InlineData(DropshipVatSchemes.NationalTriangulation)]
    [InlineData(DropshipVatSchemes.EuTriangulation)]
    [InlineData(DropshipVatSchemes.IntraEuAcquisition)]
    [InlineData(DropshipVatSchemes.IntraEuSupply)]
    [InlineData(DropshipVatSchemes.ForeignDomestic)]
    [InlineData(DropshipVatSchemes.Import)]
    [InlineData(DropshipVatSchemes.Export)]
    [InlineData(DropshipVatSchemes.OutOfScope)]
    public async Task Validate_AcceptsEveryScheme(string scheme) => Assert.Empty(await Validate(scheme, "Agreed with the auditor"));

    [Fact]
    public async Task Validate_AcceptsTheLimitsOfTheReason()
    {
        Assert.Empty(await Validate(DropshipVatSchemes.Domestic, "12345"));
        Assert.Empty(await Validate(DropshipVatSchemes.Domestic, new string('r', 500)));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(" ")]
    public async Task Validate_RequiresTheSchemeAndTheReason(string? value)
    {
        var errors = await Validate(value, value);

        Assert.Equal(["reason", "vat_scheme"], errors.Keys.Order(StringComparer.Ordinal));
        Assert.Contains("required", errors["vat_scheme"][0], StringComparison.Ordinal);
    }

    [Fact]
    public async Task Validate_RefusesAnUnknownScheme()
    {
        var errors = await Validate("mystery", "Agreed with the auditor");

        Assert.Equal(["vat_scheme"], errors.Keys);
        Assert.Contains("invalid", errors["vat_scheme"][0], StringComparison.Ordinal);
    }

    [Fact]
    public async Task Validate_BoundsTheReason()
    {
        var tooShort = await Validate(DropshipVatSchemes.Domestic, " 1234 ");
        var tooLong = await Validate(DropshipVatSchemes.Domestic, new string('r', 501));

        Assert.Contains("at least 5", tooShort["reason"][0], StringComparison.Ordinal);
        Assert.Contains("greater than 500", tooLong["reason"][0], StringComparison.Ordinal);
    }

    private async Task<IReadOnlyDictionary<string, string[]>> Validate(string? scheme, string? reason) =>
        await _harness.ValidateAsync(new OverrideDropshipmentVatSchemeCommand(Guid.NewGuid(), scheme, reason));
}
