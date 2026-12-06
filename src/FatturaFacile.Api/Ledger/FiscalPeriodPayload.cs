// <copyright file="FiscalPeriodPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.FiscalPeriods;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The fields of a fiscal period request body (Laravel "StoreFiscalPeriodRequest").
/// </summary>
public sealed class FiscalPeriodPayload
{
    private readonly JsonFieldReader _reader;
    private readonly CreateFiscalPeriodCommand _command;

    private FiscalPeriodPayload(JsonFieldReader reader, CreateFiscalPeriodCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static FiscalPeriodPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new CreateFiscalPeriodCommand
        {
            FiscalYearId = reader.ReadGuid(body, "fiscal_year_id"),
            PeriodNumber = reader.ReadInt(body, "period_number"),
            PeriodName = reader.ReadString(body, "period_name"),
            StartDate = FiscalYearPayload.ToDay(reader.ReadDate(body, "start_date")),
            EndDate = FiscalYearPayload.ToDay(reader.ReadDate(body, "end_date")),
        };
        return new FiscalPeriodPayload(reader, command);
    }

    /// <summary>
    /// Builds the create command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CreateFiscalPeriodCommand> EnsureTypesAsync(IValidator<CreateFiscalPeriodCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
