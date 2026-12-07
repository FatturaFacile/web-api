// <copyright file="DetectBezugsteuerPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.SwissVat.Bezugsteuer;
using FluentValidation;

namespace FatturaFacile.Api.SwissVat;

/// <summary>
/// Reads the body of "POST /api/v1/swiss-vat/bezugsteuer/detect" (Laravel "DetectBezugsteuerRequest").
/// </summary>
public sealed class DetectBezugsteuerPayload
{
    private readonly JsonFieldReader _reader;
    private readonly DetectBezugsteuerCommand _command;

    private DetectBezugsteuerPayload(JsonFieldReader reader, DetectBezugsteuerCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Parses the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static DetectBezugsteuerPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new DetectBezugsteuerCommand
        {
            PeriodFrom = reader.ReadDateOnly(body, "period_from").Value,
            PeriodTo = reader.ReadDateOnly(body, "period_to").Value,
        };
        return new DetectBezugsteuerPayload(reader, command);
    }

    /// <summary>
    /// Builds the command, failing with every field error at once when a value has the wrong JSON type.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<DetectBezugsteuerCommand> ToCommandAsync(IValidator<DetectBezugsteuerCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
