// <copyright file="SuisseTaxXsdValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat;
using FatturaFacile.Domain.Enums;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SwissVat;

public sealed class SuisseTaxXsdValidatorTests
{
    private static readonly QuadraturaReportDto Passing = new(true, [], 0, 0);

    [Theory]
    [InlineData("")]
    [InlineData("<broken")]
    [InlineData("<other/>")]
    public void ValidateSchema_RefusesWhatIsNotADeclaration(string xml) => Assert.NotEmpty(SuisseTaxXsdValidator.ValidateSchema(xml));

    [Fact]
    public void ValidateSchema_ReportsAViolation()
    {
        var xml = Xml().Replace("<eCH-0217:currency>CHF</eCH-0217:currency>", string.Empty, StringComparison.Ordinal);

        Assert.NotEmpty(SuisseTaxXsdValidator.ValidateSchema(xml));
    }

    [Fact]
    public void ValidateAll_AcceptsAValidDocument()
    {
        var result = SuisseTaxXsdValidator.ValidateAll(Xml(), SwissVatHarness.ValidUid, Passing);

        Assert.True(result.Valid);
        Assert.True(result.XsdValid);
        Assert.True(result.QuadraturaPassed);
        Assert.Equal("eCH-0217-v2.0", result.SchemaVersion);
        Assert.Empty(result.Errors);
        Assert.Empty(result.XsdErrors);
        Assert.Empty(result.BusinessErrors);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("CHE-000.000.000 MWST")]
    public void ValidateAll_RequiresAUid(string? uid)
    {
        var result = SuisseTaxXsdValidator.ValidateAll(Xml(), uid, Passing);

        Assert.False(result.Valid);
        Assert.True(result.XsdValid);
        Assert.Equal([SwissVatValidationTexts.English.UidMissing], result.BusinessErrors);
    }

    [Fact]
    public void ValidateAll_ChecksTheCheckDigitWithTheGivenWording()
    {
        var result = SuisseTaxXsdValidator.ValidateAll(Xml(), "CHE-123.456.789 MWST", Passing, new SwissVatValidationTexts("missing", "checksum"));

        Assert.Equal(["checksum"], result.Errors);
    }

    [Fact]
    public void ValidateAll_ListsTheBlockersAndTheSchemaErrors()
    {
        var report = new QuadraturaReportDto(
            false,
            [
                new("Q1", "blocker", false, "1.00", "2.00", "1.00", "k1"),
                new("Q2", "blocker", false, "1.00", "2.00", "1.00", "k2") { Message = "Deductions differ." },
                new("Q8", "warning", false, "x", "y", "0.00", "k8"),
            ],
            2,
            1);

        var result = SuisseTaxXsdValidator.ValidateAll("<other/>", SwissVatHarness.ValidUid, report);

        Assert.False(result.XsdValid);
        Assert.False(result.QuadraturaPassed);
        Assert.Equal(["[Q1] Expected 1.00, actual 2.00.", "[Q2] Deductions differ."], result.BusinessErrors);
        Assert.Equal([.. result.XsdErrors, .. result.BusinessErrors], result.Errors);
        Assert.Throws<ArgumentNullException>(() => SuisseTaxXsdValidator.ValidateAll("x", null, null!));
    }

    private static string Xml() => SuisseTaxXmlBuilder.Build(
        SwissVatCalculator.Calculate(new SwissVatCalculationInput(new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31), SwissVatMethod.Effective, SwissVatConsiderationBasis.Agreed, [], [], [])),
        SwissVatHarness.ValidUid,
        "Muster SA",
        true,
        "050");
}
