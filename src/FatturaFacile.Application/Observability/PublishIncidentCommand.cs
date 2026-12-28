// <copyright file="PublishIncidentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Shows an incident on the public status page, or hides it.</summary>
public sealed record PublishIncidentCommand : IRequest<AlertIncidentDto>
{
    /// <summary>Gets the incident, from the route.</summary>
    [JsonIgnore]
    public Guid Id { get; init; }

    /// <summary>Gets whether it is shown.</summary>
    public bool? Public { get; init; }

    /// <summary>Gets the public title, required when shown.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the public message.</summary>
    public string? Message { get; init; }
}
