// <copyright file="SwissVatRateScheduleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat;

namespace FatturaFacile.UnitTests.Application.SwissVat;

public sealed class SwissVatRateScheduleTests
{
    [Theory]
    [InlineData("CHE-116.281.710 MWST", true)]
    [InlineData("che116281710", true)]
    [InlineData("CHE.123.456.789", true)]
    [InlineData("CHE-12", false)]
    [InlineData("DE123456789", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void HasUidMwstFormat_ChecksTheShapeOnly(string? value, bool expected) =>
        Assert.Equal(expected, SwissVatRateSchedule.HasUidMwstFormat(value));

    [Theory]
    [InlineData("CHE-116.281.710 MWST", true)]
    [InlineData("CHE-123.456.789 MWST", false)]
    [InlineData("CHE-000.000.000", false)]
    [InlineData("1234567890", false)]
    [InlineData("12", false)]
    [InlineData(" ", false)]
    public void IsValidUidMwst_ChecksTheCheckDigit(string value, bool expected) =>
        Assert.Equal(expected, SwissVatRateSchedule.IsValidUidMwst(value));

    [Theory]
    [InlineData("CHE116281710", "CHE-116.281.710 MWST")]
    [InlineData("12", "CHE-000.000.000 MWST")]
    [InlineData(null, "CHE-000.000.000 MWST")]
    public void NormalizeUid_FormatsOrFallsBack(string? value, string expected) =>
        Assert.Equal(expected, SwissVatRateSchedule.NormalizeUid(value));
}
