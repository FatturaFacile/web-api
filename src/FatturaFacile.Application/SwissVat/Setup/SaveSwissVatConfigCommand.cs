// <copyright file="SaveSwissVatConfigCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.SwissVat.Setup;

/// <summary>
/// Saves the Swiss VAT configuration of the tenant ("PUT /api/v1/swiss-vat/config", Laravel "UpsertSwissVatConfigRequest"): the
/// row is created on the first save. A field that is not sent keeps its value (the default on the first save); a null clears a
/// nullable field and resets the others to their default.
/// </summary>
public sealed record SaveSwissVatConfigCommand : ICommand<SwissVatSettingsDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the VAT number (at most 32 characters).
    /// </summary>
    public Optional<string?> UidMwst { get; init; }

    /// <summary>
    /// Gets the accounting method (required).
    /// </summary>
    public Optional<string?> AccountingMethod { get; init; }

    /// <summary>
    /// Gets the consideration basis (required).
    /// </summary>
    public Optional<string?> ConsiderationBasis { get; init; }

    /// <summary>
    /// Gets the reporting frequency (required).
    /// </summary>
    public Optional<string?> ReportingFrequency { get; init; }

    /// <summary>
    /// Gets the primary flat rate (0.1 to 10).
    /// </summary>
    public Optional<decimal?> SssRatePrimary { get; init; }

    /// <summary>
    /// Gets the secondary flat rate (0.1 to 10).
    /// </summary>
    public Optional<decimal?> SssRateSecondary { get; init; }

    /// <summary>
    /// Gets the primary flat rate sector (at most 120 characters).
    /// </summary>
    public Optional<string?> SssSectorPrimary { get; init; }

    /// <summary>
    /// Gets the secondary flat rate sector (at most 120 characters).
    /// </summary>
    public Optional<string?> SssSectorSecondary { get; init; }

    /// <summary>
    /// Gets the rounding mode.
    /// </summary>
    public Optional<string?> RoundingMode { get; init; }

    /// <summary>
    /// Gets a value indicating whether purchases abroad are checked for the acquisition tax.
    /// </summary>
    public Optional<bool?> AutoDetectBezugsteuer { get; init; }

    /// <summary>
    /// Gets the threshold of that check (not negative).
    /// </summary>
    public Optional<decimal?> BezugsteuerThresholdChf { get; init; }

    /// <summary>
    /// Gets the default currency (three letters).
    /// </summary>
    public Optional<string?> DefaultCurrency { get; init; }

    /// <summary>
    /// Gets the canton (at most 4 characters).
    /// </summary>
    public Optional<string?> Canton { get; init; }

    /// <summary>
    /// Gets the general ledger account mapping (a JSON array or object).
    /// </summary>
    public Optional<JsonElement?> GlAccounts { get; init; }
}
