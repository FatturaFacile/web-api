// <copyright file="DossierContractDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Dossier;

/// <summary>The active contract as shown in a dossier; pay is absent when the caller may not see it.</summary>
public sealed record DossierContractDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string ContractNumber { get; init; } = string.Empty;

    /// <summary>Gets the type.</summary>
    public string ContractType { get; init; } = string.Empty;

    /// <summary>Gets the full-time equivalent percentage.</summary>
    public decimal FtePercentage { get; init; }

    /// <summary>Gets the weekly hours.</summary>
    public decimal WeeklyHours { get; init; }

    /// <summary>Gets the place of work.</summary>
    public string? WorkLocation { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the yearly salary.</summary>
    public decimal? BaseAnnualSalary { get; init; }

    /// <summary>Gets the monthly gross salary.</summary>
    public decimal? MonthlyGrossSalary { get; init; }

    /// <summary>Gets the hourly rate.</summary>
    public decimal? HourlyRate { get; init; }

    /// <summary>Gets the withholding tax tariff code.</summary>
    public string? ChQuellensteuerTariffCode { get; init; }

    /// <summary>Gets the collective agreement.</summary>
    public string? ItCcnlName { get; init; }

    /// <summary>Gets the level in the collective agreement.</summary>
    public string? ItCcnlLevel { get; init; }
}
