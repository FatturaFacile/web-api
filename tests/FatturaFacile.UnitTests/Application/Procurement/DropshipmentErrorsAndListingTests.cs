// <copyright file="DropshipmentErrorsAndListingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Dropshipments;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class DropshipmentErrorsAndListingTests
{
    [Fact]
    public void Missing_IsANotFoundWithAStableCode()
    {
        var error = DropshipmentErrors.Missing();

        Assert.IsType<EntityNotFoundException>(error);
        Assert.Equal("dropshipment_not_found", error.Code);
    }

    [Fact]
    public void VatChangeForbidden_IsAForbiddenWithAStableCode()
    {
        var error = DropshipmentErrors.VatChangeForbidden();

        Assert.IsType<ForbiddenAccessException>(error);
        Assert.Equal("dropshipment_vat_override_forbidden", error.Code);
    }

    [Fact]
    public void Listing_OffersTheColumnsOfTheDropshipmentList()
    {
        var columns = DropshipmentListing.Columns;

        Assert.NotNull(columns);
    }
}
