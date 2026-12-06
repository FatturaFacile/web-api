// <copyright file="GrIrClosingReversalPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.GrIrClosings;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The optional body of the reversal of a GR/IR closing: reason and reversal_date.
/// </summary>
public sealed class GrIrClosingReversalPayload
{
    private readonly JsonFieldReader _reader;
    private readonly string? _reason;
    private readonly DateOnly? _reversalDate;

    private GrIrClosingReversalPayload(JsonFieldReader reader, string? reason, DateOnly? reversalDate)
    {
        _reader = reader;
        _reason = reason;
        _reversalDate = reversalDate;
    }

    /// <summary>
    /// Reads the body; a missing body is an empty one.
    /// </summary>
    /// <param name="body">The JSON body, or <see langword="null"/> when the request has none.</param>
    /// <returns>The payload.</returns>
    public static GrIrClosingReversalPayload Parse(JsonElement? body)
    {
        var reader = new JsonFieldReader();
        return body is { } element
            ? new GrIrClosingReversalPayload(reader, reader.ReadString(element, "reason").Value, reader.ReadDateOnly(element, "reversal_date").Value)
            : new GrIrClosingReversalPayload(reader, reason: null, reversalDate: null);
    }

    /// <summary>
    /// Builds the command once the types and the rules are checked.
    /// </summary>
    /// <param name="id">The closing of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<ReverseGrIrClosingCommand> EnsureAsync(Guid id, IValidator<ReverseGrIrClosingCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new ReverseGrIrClosingCommand(id, _reason, _reversalDate), validator, cancellationToken);
}
