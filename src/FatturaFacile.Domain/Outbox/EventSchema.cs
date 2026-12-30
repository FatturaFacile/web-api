// <copyright file="EventSchema.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Outbox;

/// <summary>
/// A published version of an event contract, seeded from the JSON Schema files of the repository. It is global (no tenant).
/// </summary>
public sealed class EventSchema : IEntity
{
    /// <summary>Gets or sets the identifier, derived from the type and the version.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the event type.</summary>
    public string EventType { get; set; } = string.Empty;

    /// <summary>Gets or sets the contract version.</summary>
    public int Version { get; set; }

    /// <summary>Gets or sets the JSON Schema document.</summary>
    public string SchemaJson { get; set; } = string.Empty;

    /// <summary>Gets or sets when the version was registered (UTC).</summary>
    public DateTime CreatedAt { get; set; }

    /// <inheritdoc/>
    public void EnsureIdentity()
    {
        if (Id == Guid.Empty)
        {
            Id = Guid.CreateVersion7();
        }
    }
}
