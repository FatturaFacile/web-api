// <copyright file="SyncTaxSwissScheduleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Builds or updates the installment plan of an authority and tax year.</summary>
public sealed record SyncTaxSwissScheduleCommand : ICommand<TaxSwissScheduleDto>, ITransactionalRequest
{
    /// <summary>Gets the tax year.</summary>
    public int? TaxYear { get; init; }

    /// <summary>Gets the authority level.</summary>
    public string? AuthorityLevel { get; init; }

    /// <summary>Gets the canton; defaults to the profile.</summary>
    public string? CantonCode { get; init; }

    /// <summary>Gets the VAT method; defaults to the profile.</summary>
    public string? VatMethod { get; init; }

    /// <summary>Gets the year-to-date profit; read from the ledger when absent.</summary>
    public decimal? YtdProfit { get; init; }

    /// <summary>Gets the year-to-date capital.</summary>
    public decimal? YtdCapital { get; init; }

    /// <summary>Gets the estimate of the Verrechnungssteuer.</summary>
    public decimal? EstimatedAmount { get; init; }

    /// <summary>Gets the day of the computation.</summary>
    public DateOnly? AsOf { get; init; }
}
