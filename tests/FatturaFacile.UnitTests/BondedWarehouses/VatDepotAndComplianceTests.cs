// <copyright file="VatDepotAndComplianceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BondedWarehouses;

namespace FatturaFacile.UnitTests.BondedWarehouses;

/// <summary>
/// Tests of the IVA warehouse calculation and the AEO classification.
/// </summary>
public sealed class VatDepotAndComplianceTests
{
    /// <summary>The base adds the services to the goods; the VAT is rounded to cents.</summary>
    [Fact]
    public void Extraction_AddsServicesAndRounds()
    {
        var (taxable, vat, total) = VatDepotCalculator.Extraction(100.005m, 10m, 22m);

        Assert.Equal(110.01m, taxable);
        Assert.Equal(24.20m, vat);
        Assert.Equal(134.21m, total);
    }

    /// <summary>TD23 is used for TD23 extractions only.</summary>
    /// <param name="movement">The movement type.</param>
    /// <param name="expected">The document type.</param>
    [Theory]
    [InlineData("Extraction_TD22", "TD22")]
    [InlineData("Extraction_TD23", "TD23")]
    [InlineData("Extraction_LetterOfIntent_NoVAT", "TD22")]
    public void DocumentType_FollowsTheMovement(string movement, string expected) =>
        Assert.Equal(expected, VatDepotCalculator.DocumentTypeOf(movement));

    /// <summary>A variance up to 1% is minor.</summary>
    /// <param name="physical">The physical quantity.</param>
    /// <param name="ledger">The book quantity.</param>
    /// <param name="expected">The status.</param>
    [Theory]
    [InlineData(100, 100, BondedWarehouseVocabulary.DiscrepancyMatched)]
    [InlineData(99, 100, BondedWarehouseVocabulary.DiscrepancyMinor)]
    [InlineData(98, 100, BondedWarehouseVocabulary.DiscrepancyCritical)]
    [InlineData(1, 0, BondedWarehouseVocabulary.DiscrepancyCritical)]
    public void Variance_IsClassified(int physical, int ledger, string expected) =>
        Assert.Equal(expected, ComplianceClassifier.Variance(physical, ledger));

    /// <summary>The guarantee is critical from 95% and a warning from 80%.</summary>
    /// <param name="percent">The share in use.</param>
    /// <param name="expected">The status.</param>
    [Theory]
    [InlineData(10, BondedWarehouseVocabulary.DiscrepancyMatched)]
    [InlineData(80, BondedWarehouseVocabulary.DiscrepancyMinor)]
    [InlineData(95, BondedWarehouseVocabulary.DiscrepancyCritical)]
    public void CguThreshold_IsClassified(int percent, string expected) =>
        Assert.Equal(expected, ComplianceClassifier.CguThreshold(percent));
}
