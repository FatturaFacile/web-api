// <copyright file="SwissVatConfigPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.SwissVat.Setup;
using FluentValidation;

namespace FatturaFacile.Api.SwissVat;

/// <summary>
/// The body of the Swiss VAT configuration (Laravel "UpsertSwissVatConfigRequest"): "uid_mwst", "accounting_method",
/// "consideration_basis", "reporting_frequency", "sss_rate_primary", "sss_rate_secondary", "sss_sector_primary",
/// "sss_sector_secondary", "rounding_mode", "auto_detect_bezugsteuer", "bezugsteuer_threshold_chf", "default_currency", "canton"
/// and "gl_accounts".
/// </summary>
public sealed class SwissVatConfigPayload
{
    private readonly JsonFieldReader _reader;
    private readonly SaveSwissVatConfigCommand _command;

    private SwissVatConfigPayload(JsonFieldReader reader, SaveSwissVatConfigCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the body; a field of the wrong JSON type is kept as a type error.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static SwissVatConfigPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new SaveSwissVatConfigCommand
        {
            UidMwst = reader.ReadString(body, "uid_mwst"),
            AccountingMethod = reader.ReadString(body, "accounting_method"),
            ConsiderationBasis = reader.ReadString(body, "consideration_basis"),
            ReportingFrequency = reader.ReadString(body, "reporting_frequency"),
            SssRatePrimary = reader.ReadDecimal(body, "sss_rate_primary"),
            SssRateSecondary = reader.ReadDecimal(body, "sss_rate_secondary"),
            SssSectorPrimary = reader.ReadString(body, "sss_sector_primary"),
            SssSectorSecondary = reader.ReadString(body, "sss_sector_secondary"),
            RoundingMode = reader.ReadString(body, "rounding_mode"),
            AutoDetectBezugsteuer = reader.ReadBoolean(body, "auto_detect_bezugsteuer"),
            BezugsteuerThresholdChf = reader.ReadDecimal(body, "bezugsteuer_threshold_chf"),
            DefaultCurrency = reader.ReadString(body, "default_currency"),
            Canton = reader.ReadString(body, "canton"),
            GlAccounts = reader.ReadStructure(body, "gl_accounts"),
        };
        return new SwissVatConfigPayload(reader, command);
    }

    /// <summary>
    /// Builds the command, failing with the type errors and the rule violations together.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SaveSwissVatConfigCommand> ToCommandAsync(IValidator<SaveSwissVatConfigCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
