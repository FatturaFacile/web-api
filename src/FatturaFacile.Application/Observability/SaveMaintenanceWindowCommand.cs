// <copyright file="SaveMaintenanceWindowCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Schedules a window, or changes the one named by the route; omitted optional values are kept.</summary>
public sealed record SaveMaintenanceWindowCommand : IRequest<MaintenanceWindowDto>
{
    /// <summary>Gets the window to change, from the route.</summary>
    [JsonIgnore]
    public Guid? Id { get; init; }

    /// <summary>Gets the title.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the message.</summary>
    public string? Message { get; init; }

    /// <summary>Gets the affected components.</summary>
    public IReadOnlyList<string>? Components { get; init; }

    /// <summary>Gets the start.</summary>
    public DateTimeOffset? StartsAt { get; init; }

    /// <summary>Gets the end.</summary>
    public DateTimeOffset? EndsAt { get; init; }
}
