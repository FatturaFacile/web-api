// <copyright file="DetectBezugsteuerCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat.Bezugsteuer;

namespace FatturaFacile.UnitTests.Application.SwissVat.Bezugsteuer;

public sealed class DetectBezugsteuerCommandValidatorTests
{
    private readonly DetectBezugsteuerCommandValidator _validator = new();

    [Fact]
    public void BothDaysAreRequired() =>
        Assert.Equal(["period_from", "period_to"], _validator.Validate(new DetectBezugsteuerCommand()).Errors.Select(e => e.PropertyName));

    [Fact]
    public void TheEndCannotPrecedeTheStart() =>
        Assert.Equal(["period_to"], _validator.Validate(new DetectBezugsteuerCommand { PeriodFrom = new DateOnly(2026, 2, 1), PeriodTo = new DateOnly(2026, 1, 31) }).Errors.Select(e => e.PropertyName));

    [Fact]
    public void ASingleDayIsAccepted() =>
        Assert.True(_validator.Validate(new DetectBezugsteuerCommand { PeriodFrom = new DateOnly(2026, 2, 1), PeriodTo = new DateOnly(2026, 2, 1) }).IsValid);
}
