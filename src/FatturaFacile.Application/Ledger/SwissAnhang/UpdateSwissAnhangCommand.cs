// <copyright file="UpdateSwissAnhangCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.SwissAnhang;

/// <summary>
/// Saves the notes (Anhang) of a fiscal year (Laravel "FinancialStatementController@updateSwissAnhang"): the first save creates the
/// notes, then only the fields that are sent change. A null amount means zero (nothing to report for the pension fund), a null text
/// clears it and a null band restores the default band.
/// </summary>
public sealed record UpdateSwissAnhangCommand : ICommand<SwissAnhangDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the fiscal year.
    /// </summary>
    public Guid FiscalYearId { get; init; }

    /// <summary>
    /// Gets the band of full-time equivalents.
    /// </summary>
    public Optional<string?> FteBand { get; init; }

    /// <summary>
    /// Gets the valuation principles.
    /// </summary>
    public Optional<string?> ValuationPrinciples { get; init; }

    /// <summary>
    /// Gets the pledged assets amount.
    /// </summary>
    public Optional<decimal?> PledgedAssetsAmount { get; init; }

    /// <summary>
    /// Gets the details of the pledged assets.
    /// </summary>
    public Optional<string?> PledgedAssetsDetails { get; init; }

    /// <summary>
    /// Gets the leasing commitments amount.
    /// </summary>
    public Optional<decimal?> LeasingCommitmentsAmount { get; init; }

    /// <summary>
    /// Gets the details of the leasing commitments.
    /// </summary>
    public Optional<string?> LeasingCommitmentsDetails { get; init; }

    /// <summary>
    /// Gets the pension fund liabilities amount.
    /// </summary>
    public Optional<decimal?> PensionFundLiabilitiesAmount { get; init; }

    /// <summary>
    /// Gets the details of the pension fund liabilities.
    /// </summary>
    public Optional<string?> PensionFundLiabilitiesDetails { get; init; }

    /// <summary>
    /// Gets the fire insurance values (a JSON array or object).
    /// </summary>
    public Optional<JsonElement?> FireInsuranceValues { get; init; }

    /// <summary>
    /// Gets the events after the balance sheet date.
    /// </summary>
    public Optional<string?> SubsequentEvents { get; init; }

    /// <summary>
    /// Gets the auditor fees for the audit.
    /// </summary>
    public Optional<decimal?> AuditorFeesAudit { get; init; }

    /// <summary>
    /// Gets the auditor fees for other services.
    /// </summary>
    public Optional<decimal?> AuditorFeesOther { get; init; }

    /// <summary>
    /// Gets the other disclosures (a JSON array or object).
    /// </summary>
    public Optional<JsonElement?> ExtraDisclosures { get; init; }
}
