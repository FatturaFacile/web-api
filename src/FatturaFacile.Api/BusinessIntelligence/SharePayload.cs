// <copyright file="SharePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.BusinessIntelligence;
using FluentValidation;

namespace FatturaFacile.Api.BusinessIntelligence;

/// <summary>Reads the body of a share.</summary>
public static class SharePayload
{
    /// <summary>Builds the command.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveShareCommand> ReadAsync(JsonElement body, IValidator<SaveShareCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveShareCommand(
            reader.ReadString(body, "resource_type").Value,
            reader.ReadGuid(body, "resource_id").Value,
            reader.ReadGuid(body, "user_id").Value,
            reader.ReadString(body, "permission").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
