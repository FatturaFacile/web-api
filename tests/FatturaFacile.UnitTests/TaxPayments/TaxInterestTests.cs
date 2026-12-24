// <copyright file="TaxInterestTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.TaxPayments;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.TaxPayments;

namespace FatturaFacile.UnitTests.TaxPayments;

/// <summary>Tests <see cref="TaxLegalInterest"/> and <see cref="TaxSwissInterest"/>.</summary>
public sealed class TaxInterestTests
{
    /// <summary>The legal interest is split by year, and interest starts the day after the due date.</summary>
    [Fact]
    public void Legal_SplitsByYearAndRate()
    {
        TaxLegalInterestRate[] rates =
        [
            new() { ValidFrom = new DateOnly(2025, 1, 1), ValidTo = new DateOnly(2025, 12, 31), AnnualPercent = 2m },
            new() { ValidFrom = new DateOnly(2026, 1, 1), AnnualPercent = 1.6m },
        ];

        var (total, years) = TaxLegalInterest.Compute(10000m, new DateOnly(2025, 12, 21), new DateOnly(2026, 1, 10), rates);

        Assert.Equal(9.86m, total);
        Assert.Equal([2025, 2026], years.Select(y => y.Year));
        Assert.Equal(10, years[0].Days);
        Assert.Equal(new DateOnly(2025, 12, 22), years[0].Segments[0].From);
        Assert.Equal(4.38m, years[1].Amount);
    }

    /// <summary>A day without a rate is refused and a zero principal yields nothing.</summary>
    [Fact]
    public void Legal_WithoutRate_IsRefused()
    {
        var error = Assert.Throws<BusinessRuleViolationException>(() => TaxLegalInterest.Compute(1m, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 2), []));

        Assert.Equal("tax_payments_interest_rate_missing", error.Code);
        Assert.Equal(0m, TaxLegalInterest.Compute(0m, new DateOnly(2026, 1, 1), new DateOnly(2026, 2, 1), []).Total);
    }

    /// <summary>Early payments earn remunerative interest; late and open amounts owe default interest.</summary>
    [Fact]
    public void Swiss_ComputesBothKinds()
    {
        var rule = new TaxSwissAuthorityRule { RemunerativeRate = 1m, DefaultRate = 4m, DayBasis = 360, GraceDays = 0 };
        TaxSwissInstallment[] installments =
        [
            new() { DueDate = new DateOnly(2026, 3, 31), BilledAmount = 3600m, PaidAmount = 3600m, PaymentDate = new DateOnly(2026, 3, 1) },
            new() { DueDate = new DateOnly(2026, 3, 31), BilledAmount = 3600m, PaidAmount = 1800m, PaymentDate = new DateOnly(2026, 4, 30) },
        ];

        var result = TaxSwissInterest.Calculate(installments, new DateOnly(2026, 6, 29), rule);

        Assert.Equal(3m, result.Remunerative);
        Assert.Equal(24m, result.Default);
        Assert.Equal(3, result.Lines.Count);
    }
}
