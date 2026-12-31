// <copyright file="SavedQueryPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.BusinessIntelligence;
using FluentValidation;

namespace FatturaFacile.Api.BusinessIntelligence;

/// <summary>Reads the bodies of the saved query and explorer requests.</summary>
public static class SavedQueryPayload
{
    /// <summary>Reads a new saved query.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateSavedQueryCommand> ReadCreateAsync(
        JsonElement body,
        IValidator<CreateSavedQueryCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateSavedQueryCommand(
            reader.ReadString(body, "name").Value,
            reader.ReadString(body, "description").Value,
            reader.ReadString(body, "dataset").Value,
            reader.ReadStructure(body, "spec").Value,
            reader.ReadStringList(body, "calculated_measures").Value,
            reader.ReadStructure(body, "pivot").Value,
            reader.ReadString(body, "visibility").Value,
            reader.ReadString(body, "snapshot_frequency").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the changes of a saved query.</summary>
    /// <param name="body">The body.</param>
    /// <param name="id">The identifier.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateSavedQueryCommand> ReadUpdateAsync(
        JsonElement body,
        Guid id,
        IValidator<UpdateSavedQueryCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateSavedQueryCommand(
            id,
            reader.ReadString(body, "name"),
            reader.ReadString(body, "description"),
            reader.ReadString(body, "dataset"),
            reader.ReadStructure(body, "spec"),
            reader.ReadStringList(body, "calculated_measures"),
            reader.ReadStructure(body, "pivot"),
            reader.ReadString(body, "visibility"),
            reader.ReadString(body, "snapshot_frequency"));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads an explorer request.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The query.</returns>
    public static Task<RunExplorerQuery> ReadExplorerAsync(
        JsonElement body,
        IValidator<RunExplorerQuery> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new RunExplorerQuery(
            reader.ReadString(body, "dataset").Value,
            reader.ReadStructure(body, "spec").Value,
            reader.ReadStringList(body, "calculated_measures").Value,
            reader.ReadStructure(body, "pivot").Value);
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }
}
