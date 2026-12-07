// <copyright file="VatPeriodSettlementErrorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.VatPeriods;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class VatPeriodSettlementErrorsTests
{
    [Fact]
    public void Missing_IsANotFoundWithItsCode() =>
        Assert.Equal(VatPeriodSettlementErrors.PeriodNotFound, VatPeriodSettlementErrors.Missing().Code);

    [Fact]
    public void AlreadyLocked_IsAValidationErrorOnThePeriod() =>
        Assert.Equal(["period"], VatPeriodSettlementErrors.AlreadyLocked().Errors.Keys);
}
