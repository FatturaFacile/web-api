// <copyright file="SupplierDocumentCatalogueTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SupplierPortals;

namespace FatturaFacile.UnitTests.SupplierPortals;

/// <summary>Tests of the standard compliance documents and of the verification status.</summary>
public sealed class SupplierDocumentCatalogueTests
{
    /// <summary>The codes are unique and only the standard ones have dictionary keys.</summary>
    [Fact]
    public void Catalogue_HasUniqueCodesAndKeys()
    {
        Assert.Equal(SupplierDocumentCatalogue.All.Count, SupplierDocumentCatalogue.All.Select(t => t.Code).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal("SUPPLIER_QUALIFICATION.DOC.DURC.NAME", SupplierDocumentCatalogue.TextKey("DURC", "NAME"));
        Assert.Null(SupplierDocumentCatalogue.TextKey("NDA", "NAME"));
        Assert.Equal([30, 15, 7, 0], SupplierDocumentCatalogue.AlertSteps("DURC", 30));
        Assert.Equal([45, 30, 15, 7, 0], SupplierDocumentCatalogue.AlertSteps("NDA", 45));
    }

    /// <summary>Only high and critical requirements block.</summary>
    /// <param name="criticality">The criticality.</param>
    /// <param name="blocking">Whether it blocks.</param>
    [Theory]
    [InlineData("low", false)]
    [InlineData("medium", false)]
    [InlineData("high", true)]
    [InlineData("critical", true)]
    public void IsBlocking_ForHighAndCritical(string criticality, bool blocking) =>
        Assert.Equal(blocking, SupplierDocumentCatalogue.IsBlocking(criticality));

    /// <summary>The stored status and the expiry give the verification status.</summary>
    /// <param name="status">The stored status.</param>
    /// <param name="expired">Whether it is past its expiry.</param>
    /// <param name="expected">The verification status.</param>
    [Theory]
    [InlineData("submitted", false, "PENDING_REVIEW")]
    [InlineData("accepted", false, "APPROVED")]
    [InlineData("accepted", true, "EXPIRED")]
    [InlineData("rejected", false, "REJECTED")]
    [InlineData("superseded", false, "SUPERSEDED")]
    public void VerificationStatus_FollowsStatusAndExpiry(string status, bool expired, string expected)
    {
        var document = new DocumentSubmissionDto(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "DURC", "DURC", status, null, null, null, expired, false, null, null, null, "internal", null, null, null);

        Assert.Equal(expected, document.VerificationStatus);
    }
}
