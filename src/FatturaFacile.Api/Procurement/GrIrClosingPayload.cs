// <copyright file="GrIrClosingPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.GrIrClosings;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The body of the run of a GR/IR closing: period ("yyyy-MM").
/// </summary>
public sealed class GrIrClosingPayload
{
    private readonly JsonFieldReader _reader;
    private readonly string? _period;

    private GrIrClosingPayload(JsonFieldReader reader, string? period)
    {
        _reader = reader;
        _period = period;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static GrIrClosingPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        return new GrIrClosingPayload(reader, reader.ReadString(body, "period").Value);
    }

    /// <summary>
    /// Builds the command once the types and the rules are checked.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<RunGrIrClosingCommand> EnsureAsync(IValidator<RunGrIrClosingCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new RunGrIrClosingCommand(_period), validator, cancellationToken);
}
