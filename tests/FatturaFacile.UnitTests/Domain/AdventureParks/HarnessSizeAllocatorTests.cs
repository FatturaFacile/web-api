// <copyright file="HarnessSizeAllocatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;

namespace FatturaFacile.UnitTests.Domain.AdventureParks;

public sealed class HarnessSizeAllocatorTests
{
    [Fact]
    public void AVisitorGetsTheRecommendedSizeWhenTheTicketHoldsOne()
    {
        var sizes = HarnessSizeAllocator.Allocate(["ADULT", "JUNIOR"], [("JUNIOR", 1), ("ADULT", 1)]);

        Assert.Equal(["ADULT", "JUNIOR"], sizes);
    }

    [Fact]
    public void AVisitorWhoseSizeIsGone_TakesTheClosestSizeThatIsLeft()
    {
        var sizes = HarnessSizeAllocator.Allocate(["ADULT", "ADULT", "BABY"], [("ADULT", 1), ("JUNIOR", 1), ("XL", 1)]);

        Assert.Equal(["ADULT", "JUNIOR", "XL"], sizes);
    }

    [Fact]
    public void WhenTheDistanceIsTheSame_TheSmallerSizeWins()
    {
        var sizes = HarnessSizeAllocator.Allocate(["ADULT", "ADULT"], [("ADULT", 1), ("XL", 1), ("JUNIOR", 1)]);

        Assert.Equal(["ADULT", "JUNIOR"], sizes);
    }

    [Fact]
    public void WithNothingLeft_TheVisitorKeepsTheRecommendedSize()
    {
        var sizes = HarnessSizeAllocator.Allocate(["XL", "BABY"], [("ADULT", 1)]);

        Assert.Equal(["ADULT", "BABY"], sizes);
        Assert.Equal(["XL"], HarnessSizeAllocator.Allocate(["XL"], []));
    }

    [Fact]
    public void LinesOfTheSameSizeAddUp()
    {
        var sizes = HarnessSizeAllocator.Allocate(["JUNIOR", "JUNIOR"], [("JUNIOR", 1), ("JUNIOR", 1)]);

        Assert.Equal(["JUNIOR", "JUNIOR"], sizes);
    }

    [Fact]
    public void ASizeOutsideTheBookableOnes_CountsAsTheFirst()
    {
        var sizes = HarnessSizeAllocator.Allocate(["ADULT", "UNIVERSAL"], [("ADULT", 1), ("UNIVERSAL", 1)]);

        Assert.Equal(["ADULT", "UNIVERSAL"], sizes);
    }

    [Fact]
    public void TheInputsAreRequired()
    {
        Assert.Throws<ArgumentNullException>(() => HarnessSizeAllocator.Allocate(null!, []));
        Assert.Throws<ArgumentNullException>(() => HarnessSizeAllocator.Allocate([], null!));
    }
}
