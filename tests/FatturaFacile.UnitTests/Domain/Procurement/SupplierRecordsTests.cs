// <copyright file="SupplierRecordsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Domain.Procurement;

public sealed class SupplierRecordsTests
{
    [Fact]
    public void Category_DescribeReplacesTheFieldsAndRejectsBlankCodes()
    {
        var category = new SupplierCategory(" RAW ", "Raw");
        var tenant = Guid.NewGuid();
        var company = Guid.NewGuid();
        category.AssignTenant(tenant);
        category.AssignCompany(company);

        category.Describe("PKG", "Packaging", "  ", isActive: false);

        Assert.Equal(("PKG", "Packaging", null, false, tenant, company), (category.Code, category.Name, category.Description, category.IsActive, category.TenantId, category.CompanyId));
        category.Describe("PKG", "Packaging", " text ", isActive: true);
        Assert.Equal("text", category.Description);
        Assert.Throws<ArgumentException>(() => category.Describe(" ", "Packaging", null, isActive: true));
    }

    [Fact]
    public void Document_DescribeStoresTheFieldsAndKnowsWhenItExpires()
    {
        var supplier = Guid.NewGuid();
        var attachment = Guid.NewGuid();
        var document = new SupplierDocument(supplier, "DURC");
        document.AssignTenant(Guid.NewGuid());

        document.Describe(" REF ", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 1), isMandatory: true, attachment, " note ");

        Assert.Equal((supplier, "DURC", "REF", true, attachment, "note"), (document.SupplierId, document.DocumentType, document.Reference, document.IsMandatory, document.AttachmentId, document.Notes));
        Assert.False(document.IsExpired(new DateOnly(2026, 12, 1)));
        Assert.True(document.IsExpired(new DateOnly(2026, 12, 2)));
        document.Describe(null, null, null, isMandatory: false, null, null);
        Assert.False(document.IsExpired(new DateOnly(2100, 1, 1)));
    }

    [Fact]
    public void Evaluation_ConcludeRoundsAndValidates()
    {
        var evaluation = new SupplierEvaluation(Guid.NewGuid(), Guid.NewGuid(), new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31));
        evaluation.AssignTenant(Guid.NewGuid());
        evaluation.AssignCompany(Guid.NewGuid());

        evaluation.Conclude(90.126m, 80m, 70m, "C", isApprovedVendor: false, " ok ");

        Assert.Equal((90.13m, 80m, 70m, "C", false, "ok"), (evaluation.OnTimeDeliveryRate, evaluation.QualityAcceptanceRate, evaluation.PriceCompetitivenessScore, evaluation.OverallRating, evaluation.IsApprovedVendor, evaluation.Comments));
        Assert.Throws<ArgumentOutOfRangeException>(() => evaluation.Conclude(101m, 80m, 70m, "C", isApprovedVendor: false, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => evaluation.Conclude(1m, -1m, 70m, "C", isApprovedVendor: false, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => evaluation.Conclude(1m, 1m, 101m, "C", isApprovedVendor: false, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => evaluation.Conclude(1m, 1m, 1m, "Q", isApprovedVendor: false, null));
    }

    [Fact]
    public void Evaluation_RejectsAPeriodThatEndsBeforeItStarts() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new SupplierEvaluation(Guid.NewGuid(), Guid.NewGuid(), new DateOnly(2026, 2, 1), new DateOnly(2026, 1, 1)));

    [Theory]
    [InlineData(79.99, "high")]
    [InlineData(80, "medium")]
    [InlineData(94.99, "medium")]
    [InlineData(95, "low")]
    public void Scorecard_RiskFollowsTheOtifBands(double otif, string expected) =>
        Assert.Equal(expected, SupplierScorecard.RiskFor(Math.Round((decimal)otif, 8, MidpointRounding.ToEven)));

    [Fact]
    public void Scorecard_RecordRoundsTheOtifAndReadsTheRiskBeforeRounding()
    {
        var scorecard = new SupplierScorecard(Guid.NewGuid(), 2026, 4);
        scorecard.AssignTenant(Guid.NewGuid());
        scorecard.AssignCompany(Guid.NewGuid());
        Assert.Equal((100m, "low", "{}"), (scorecard.OtifPercentage, scorecard.RiskLevel, scorecard.ScorecardData));

        scorecard.Record(94.996m, isAvlActive: false, /*lang=json,strict*/ "{\"a\":1}");

        Assert.Equal((95m, "medium", false, /*lang=json,strict*/ "{\"a\":1}", 0, 0m, 100m), (scorecard.OtifPercentage, scorecard.RiskLevel, scorecard.IsAvlActive, scorecard.ScorecardData, scorecard.DefectPpm, scorecard.CostSavingsAmount, scorecard.ComplianceScore));
        Assert.Throws<ArgumentException>(() => scorecard.Record(1m, isAvlActive: true, " "));
    }
}
