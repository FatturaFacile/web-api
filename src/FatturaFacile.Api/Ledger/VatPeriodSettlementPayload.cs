// <copyright file="VatPeriodSettlementPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.VatPeriods;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The body of the preview and of the lock of a VAT period (Laravel "PreviewVatSettlementPeriodRequest"): "period_type", "year" and
/// "period".
/// </summary>
public sealed class VatPeriodSettlementPayload
{
    private readonly JsonFieldReader _reader;
    private readonly string? _periodType;
    private readonly int? _year;
    private readonly int? _period;

    private VatPeriodSettlementPayload(JsonFieldReader reader, string? periodType, int? year, int? period)
    {
        _reader = reader;
        _periodType = periodType;
        _year = year;
        _period = period;
    }

    /// <summary>
    /// Reads the body; a field of the wrong JSON type is kept as a type error.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static VatPeriodSettlementPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        return new VatPeriodSettlementPayload(
            reader,
            reader.ReadString(body, "period_type").Value,
            reader.ReadInt(body, "year").Value,
            reader.ReadInt(body, "period").Value);
    }

    /// <summary>
    /// Builds the preview query, failing with the type errors and the rule violations together.
    /// </summary>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public Task<PreviewVatPeriodSettlementQuery> ToPreviewAsync(IValidator<PreviewVatPeriodSettlementQuery> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new PreviewVatPeriodSettlementQuery { PeriodType = _periodType, Year = _year, Period = _period }, validator, cancellationToken);

    /// <summary>
    /// Builds the lock command, failing with the type errors and the rule violations together.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<LockVatPeriodSettlementCommand> ToLockAsync(IValidator<LockVatPeriodSettlementCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new LockVatPeriodSettlementCommand { PeriodType = _periodType, Year = _year, Period = _period }, validator, cancellationToken);
}
