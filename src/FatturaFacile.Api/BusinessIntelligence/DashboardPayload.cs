// <copyright file="DashboardPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.BusinessIntelligence;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.BusinessIntelligence;

/// <summary>Reads the bodies of the dashboard endpoints.</summary>
public static class DashboardPayload
{
    /// <summary>Builds the command that creates a dashboard.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateDashboardCommand> ReadCreateAsync(
        JsonElement body,
        IValidator<CreateDashboardCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateDashboardCommand(
            reader.ReadString(body, "name").Value,
            reader.ReadString(body, "description").Value,
            reader.ReadString(body, "visibility").Value,
            reader.ReadStructure(body, "filters").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Builds the command that changes a dashboard: absent properties stay as they are.</summary>
    /// <param name="body">The body.</param>
    /// <param name="id">The dashboard.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateDashboardCommand> ReadUpdateAsync(
        JsonElement body,
        Guid id,
        IValidator<UpdateDashboardCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateDashboardCommand(
            id,
            reader.ReadString(body, "name"),
            reader.ReadString(body, "description"),
            reader.ReadString(body, "visibility"),
            reader.ReadStructure(body, "filters"));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Builds the command that saves the layout.</summary>
    /// <param name="body">The body.</param>
    /// <param name="id">The dashboard.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveDashboardLayoutCommand> ReadLayoutAsync(
        JsonElement body,
        Guid id,
        IValidator<SaveDashboardLayoutCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var items = reader.ReadArray(body, "layout").Value;
        var command = new SaveDashboardLayoutCommand(id, items is null ? null : [.. items.Select(Placement)]);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    // A value of another type stays null, so the validator reports it as missing under "layout[n].property".
    private static WidgetPlacement Placement(JsonElement item) => new(
        Property(item, "id") is { ValueKind: JsonValueKind.String } id && id.TryGetGuid(out var guid) ? guid : null,
        Number(item, "x"),
        Number(item, "y"),
        Number(item, "w"),
        Number(item, "h"));

    private static JsonElement? Property(JsonElement item, string name) =>
        item.ValueKind == JsonValueKind.Object && item.TryGetProperty(name, out var value) ? value : null;

    private static int? Number(JsonElement item, string name) =>
        Property(item, name) is { ValueKind: JsonValueKind.Number } value && value.TryGetInt32(out var number) ? number : null;
}
