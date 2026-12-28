// <copyright file="TaxSwissScheduleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxPayments;

/// <summary>An installment plan.</summary>
public sealed record TaxSwissScheduleDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the tax year.</summary>
    public int TaxYear { get; init; }

    /// <summary>Gets the canton.</summary>
    public string CantonCode { get; init; } = string.Empty;

    /// <summary>Gets the authority level.</summary>
    public string AuthorityLevel { get; init; } = string.Empty;

    /// <summary>Gets the VAT method.</summary>
    public string VatMethod { get; init; } = string.Empty;

    /// <summary>Gets the year-to-date profit.</summary>
    public decimal YtdProfit { get; init; }

    /// <summary>Gets the year-to-date capital.</summary>
    public decimal YtdCapital { get; init; }

    /// <summary>Gets the advances paid.</summary>
    public decimal PaidAdvancesTotal { get; init; }

    /// <summary>Gets the estimated liability.</summary>
    public decimal EstimatedFinalTaxLiability { get; init; }

    /// <summary>Gets the estimate less the advances.</summary>
    public decimal EstimatedBalanceDelta { get; init; }

    /// <summary>Gets the remunerative rate.</summary>
    public decimal CompensatoryInterestRate { get; init; }

    /// <summary>Gets the default rate.</summary>
    public decimal DefaultInterestRate { get; init; }

    /// <summary>Gets the remunerative interest.</summary>
    public decimal RemunerativeInterest { get; init; }

    /// <summary>Gets the default interest.</summary>
    public decimal DefaultInterest { get; init; }

    /// <summary>Gets the interest balance.</summary>
    public decimal CalculatedInterestDelta { get; init; }

    /// <summary>Gets the synchronisation day.</summary>
    public DateOnly? SyncedOn { get; init; }

    /// <summary>Gets the latest payment order.</summary>
    public Guid? Pain001ExportId { get; init; }

    /// <summary>Gets the installments.</summary>
    public IReadOnlyList<TaxSwissInstallmentDto> Installments { get; init; } = [];
}
