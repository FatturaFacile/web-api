// <copyright file="SaveCrmSegmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Segments;

/// <summary>Creates or changes a segment.</summary>
public sealed record SaveCrmSegmentCommand : ICommand<CrmSegmentDto>
{
    /// <summary>Gets the segment, or null to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the entity; it cannot change.</summary>
    public string? Entity { get; init; }

    /// <summary>Gets the conditions.</summary>
    public JsonElement? Filters { get; init; }

    /// <summary>Gets a value indicating whether it is in use.</summary>
    public bool? IsActive { get; init; }
}
