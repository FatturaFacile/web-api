// <copyright file="SnapshotPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.BusinessIntelligence;
using FluentValidation;

namespace FatturaFacile.Api.BusinessIntelligence;

/// <summary>Reads the body of a snapshot request.</summary>
public static class SnapshotPayload
{
    /// <summary>Reads the body.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateSnapshotCommand> ReadAsync(
        JsonElement body,
        IValidator<CreateSnapshotCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateSnapshotCommand(reader.ReadString(body, "source_type").Value, reader.ReadGuid(body, "source_id").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
