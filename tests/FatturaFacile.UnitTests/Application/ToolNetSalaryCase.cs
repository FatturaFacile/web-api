// <copyright file="ToolNetSalaryCase.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Tools.NetSalary;

namespace FatturaFacile.UnitTests.Application;

/// <summary>A valid net salary input of which a test changes what it is about.</summary>
public sealed record ToolNetSalaryCase
{
    public int Year { get; init; } = 2026;

    public decimal Amount { get; init; } = 6500m;

    public string Period { get; init; } = "month";

    public string Canton { get; init; } = "TI";

    public string Situation { get; init; } = "resident";

    public int? BirthYear { get; init; }

    public decimal? Nbu { get; init; } = 1.2m;

    public decimal? Bvg { get; init; }

    public decimal? Manual { get; init; }

    public bool Married { get; init; }

    public bool Spouse { get; init; }

    public int Children { get; init; }

    public decimal? Here { get; init; }

    public decimal? Total { get; init; }

    public decimal? Fx { get; init; }

    public decimal? Surcharge { get; init; }

    public NetSalaryInput ToInput() => new()
    {
        Year = Year,
        Amount = Amount,
        Period = Period,
        SalariesPerYear = 13,
        BirthYear = BirthYear ?? (Year - 35),
        Canton = Canton,
        Situation = Situation,
        NbuRatePercent = Nbu,
        BvgMonthly = Bvg,
        ManualSourceRatePercent = Manual,
        Married = Married,
        SpouseWorks = Spouse,
        Children = Children,
        WorkloadHerePercent = Here,
        WorkloadTotalPercent = Total,
        EurPerChf = Fx,
        ItalianSurchargePercent = Surcharge,
    };
}
