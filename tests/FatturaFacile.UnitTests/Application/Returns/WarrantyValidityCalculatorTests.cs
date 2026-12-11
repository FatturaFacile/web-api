// <copyright file="WarrantyValidityCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Returns.Warranties;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.UnitTests.Application.Returns;

public sealed class WarrantyValidityCalculatorTests
{
    private static readonly DateOnly Start = new(2026, 3, 1);
    private static readonly DateOnly End = new(2026, 3, 31);

    [Fact]
    public void Check_IsValidInsideThePeriodAndCountsTheDaysLeft()
    {
        var warranty = new Warranty(Guid.NewGuid(), Guid.NewGuid(), Start, End);

        Assert.Equal(new WarrantyValidityDto(true, null, new DateOnly(2026, 3, 10), 21), WarrantyValidityCalculator.Check(warranty, new DateOnly(2026, 3, 10)));
        Assert.Equal(new WarrantyValidityDto(true, null, Start, 30), WarrantyValidityCalculator.Check(warranty, Start));
        Assert.Equal(new WarrantyValidityDto(true, null, End, 0), WarrantyValidityCalculator.Check(warranty, End));
    }

    [Fact]
    public void Check_GivesTheReasonOutsideThePeriod()
    {
        var warranty = new Warranty(Guid.NewGuid(), Guid.NewGuid(), Start, End);

        Assert.Equal(new WarrantyValidityDto(false, "not_started", Start.AddDays(-1), 0), WarrantyValidityCalculator.Check(warranty, Start.AddDays(-1)));
        Assert.Equal(new WarrantyValidityDto(false, "expired", End.AddDays(1), 0), WarrantyValidityCalculator.Check(warranty, End.AddDays(1)));
    }

    [Fact]
    public void Check_AVoidWarrantyCoversNothing()
    {
        var warranty = new Warranty(Guid.NewGuid(), Guid.NewGuid(), Start, End);
        warranty.Void("Mistake");

        Assert.Equal(new WarrantyValidityDto(false, "void", new DateOnly(2026, 3, 10), 0), WarrantyValidityCalculator.Check(warranty, new DateOnly(2026, 3, 10)));
    }

    [Fact]
    public void Check_RefusesANullWarranty() =>
        _ = Assert.Throws<ArgumentNullException>(() => WarrantyValidityCalculator.Check(null!, Start));
}
