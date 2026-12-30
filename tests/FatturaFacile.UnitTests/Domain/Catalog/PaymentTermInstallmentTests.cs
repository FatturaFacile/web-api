// <copyright file="PaymentTermInstallmentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;

namespace FatturaFacile.UnitTests.Domain.Catalog;

public sealed class PaymentTermInstallmentTests
{
    [Fact]
    public void Constructor_StoresTheValues()
    {
        var term = Guid.NewGuid();
        var tenant = Guid.NewGuid();

        var installment = new PaymentTermInstallment(term, tenant, 2, 50m, 60);

        Assert.Equal(term, installment.PaymentTermId);
        Assert.Equal(tenant, installment.TenantId);
        Assert.Equal(2, installment.Sequence);
        Assert.Equal(50m, installment.Percent);
        Assert.Equal(60, installment.Days);
    }

    [Fact]
    public void Constructor_AcceptsTheBoundaries()
    {
        var installment = new PaymentTermInstallment(Guid.NewGuid(), null, 1, 100m, 0);

        Assert.Null(installment.TenantId);
        Assert.Equal(100m, installment.Percent);
        Assert.Equal(0, installment.Days);
        Assert.Equal(PaymentTerm.MaxDays, new PaymentTermInstallment(Guid.NewGuid(), null, 1, 0.01m, PaymentTerm.MaxDays).Days);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(100.5)]
    public void Constructor_InvalidPercent_Throws(double percent) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new PaymentTermInstallment(Guid.NewGuid(), null, 1, Math.Round((decimal)percent, 8, MidpointRounding.ToEven), 10));

    [Theory]
    [InlineData(-1)]
    [InlineData(366)]
    public void Constructor_InvalidDays_Throws(int days) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new PaymentTermInstallment(Guid.NewGuid(), null, 1, 50m, days));
}
