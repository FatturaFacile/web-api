// <copyright file="FiscalYearPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The fields of a fiscal year request body (Laravel "StoreFiscalYearRequest").
/// </summary>
public sealed class FiscalYearPayload
{
    private readonly JsonFieldReader _reader;
    private readonly CreateFiscalYearCommand _command;

    private FiscalYearPayload(JsonFieldReader reader, CreateFiscalYearCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static FiscalYearPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new CreateFiscalYearCommand
        {
            YearCode = reader.ReadString(body, "year_code"),
            StartDate = ToDay(reader.ReadDate(body, "start_date")),
            EndDate = ToDay(reader.ReadDate(body, "end_date")),
        };
        return new FiscalYearPayload(reader, command);
    }

    /// <summary>
    /// Builds the create command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CreateFiscalYearCommand> EnsureTypesAsync(IValidator<CreateFiscalYearCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);

    /// <summary>
    /// Narrows a parsed date to its calendar day.
    /// </summary>
    /// <param name="value">The parsed date.</param>
    /// <returns>The day, <see langword="null"/> or not sent.</returns>
    internal static Optional<DateOnly?> ToDay(Optional<DateTime?> value)
    {
        if (!value.HasValue)
        {
            return default;
        }

        DateOnly? day = value.Value is { } date ? DateOnly.FromDateTime(date) : null;
        return new Optional<DateOnly?>(day);
    }
}
