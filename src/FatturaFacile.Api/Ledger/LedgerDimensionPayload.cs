// <copyright file="LedgerDimensionPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.Dimensions;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The fields of a cost center or profit center request body (Laravel "StoreDimensionRequest").
/// </summary>
public sealed class LedgerDimensionPayload
{
    private readonly JsonFieldReader _reader;
    private readonly SaveDimensionCommand _command;

    private LedgerDimensionPayload(JsonFieldReader reader, SaveDimensionCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="kind">The kind of dimension.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static LedgerDimensionPayload Parse(JsonElement body, DimensionKind kind)
    {
        var reader = new JsonFieldReader();
        var command = new SaveDimensionCommand(kind)
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return new LedgerDimensionPayload(reader, command);
    }

    /// <summary>
    /// Builds the save command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="id">The center to change, or <see langword="null"/> to create one.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SaveDimensionCommand> EnsureTypesAsync(Guid? id, IValidator<SaveDimensionCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command with { Id = id }, validator, cancellationToken);
}
