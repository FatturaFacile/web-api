// <copyright file="CreateCompanyCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Companies;

namespace FatturaFacile.UnitTests.Application.Platform.Companies;

public sealed class CreateCompanyCommandValidatorTests
{
    private static readonly CreateCompanyCommand Valid = new()
    {
        Code = "ACME_01-x",
        LegalName = "Acme SA",
        TradeName = "Acme",
        VatNumber = "CHE-123.456.789",
        TaxCode = "TX",
        Country = "CH",
        Currency = "CHF",
    };

    private readonly CreateCompanyCommandValidator _validator = new();

    public static TheoryData<CreateCompanyCommand, string> InvalidCommands => new()
    {
        { Valid with { Code = string.Empty }, nameof(CreateCompanyCommand.Code) },
        { Valid with { Code = new string('A', 51) }, nameof(CreateCompanyCommand.Code) },
        { Valid with { Code = "AC ME" }, nameof(CreateCompanyCommand.Code) },
        { Valid with { LegalName = string.Empty }, nameof(CreateCompanyCommand.LegalName) },
        { Valid with { LegalName = new string('a', 256) }, nameof(CreateCompanyCommand.LegalName) },
        { Valid with { TradeName = new string('a', 256) }, nameof(CreateCompanyCommand.TradeName) },
        { Valid with { VatNumber = new string('1', 31) }, nameof(CreateCompanyCommand.VatNumber) },
        { Valid with { TaxCode = new string('1', 31) }, nameof(CreateCompanyCommand.TaxCode) },
        { Valid with { Country = string.Empty }, nameof(CreateCompanyCommand.Country) },
        { Valid with { Country = "CHE" }, nameof(CreateCompanyCommand.Country) },
        { Valid with { Currency = string.Empty }, nameof(CreateCompanyCommand.Currency) },
        { Valid with { Currency = "EU" }, nameof(CreateCompanyCommand.Currency) },
    };

    [Fact]
    public void Validate_ValidCommand_Passes() => Assert.True(_validator.Validate(Valid).IsValid);

    [Fact]
    public void Validate_OptionalFieldsNull_Passes() =>
        Assert.True(_validator.Validate(Valid with { TradeName = null, VatNumber = null, TaxCode = null }).IsValid);

    [Theory]
    [MemberData(nameof(InvalidCommands), DisableDiscoveryEnumeration = true)]
    public void Validate_InvalidField_ReportsThatField(CreateCompanyCommand command, string property)
    {
        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.All(result.Errors, e => Assert.Equal(property, e.PropertyName));
    }
}
