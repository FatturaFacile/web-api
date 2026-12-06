// <copyright file="SupplierQualificationExpiryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Domain.Procurement;

public sealed class SupplierQualificationExpiryTests
{
    [Fact]
    public void ExpireQualification_SetsTheStatusAndKeepsTheQualificationAndReviewDays()
    {
        var supplier = new Supplier(Guid.NewGuid(), "SUP-1", "Acme");
        supplier.Qualify(SupplierQualificationStatuses.Preferred, new DateOnly(2027, 1, 1), new DateOnly(2026, 6, 1));

        supplier.ExpireQualification();

        Assert.Equal(SupplierQualificationStatuses.Expired, supplier.QualificationStatus);
        Assert.Equal((new DateOnly(2026, 6, 1), new DateOnly(2027, 1, 1)), (supplier.QualifiedAt!.Value, supplier.QualificationReviewDate!.Value));
    }

    [Fact]
    public void AnExpiredSupplierCanNoLongerOrder()
    {
        var supplier = new Supplier(Guid.NewGuid(), "SUP-1", "Acme");

        supplier.ExpireQualification();

        Assert.False(SupplierQualificationStatuses.CanOrder(supplier.QualificationStatus));
    }
}
