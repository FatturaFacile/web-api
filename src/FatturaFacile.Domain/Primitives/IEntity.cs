// <copyright file="IEntity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Primitives;

/// <summary>
/// Contract of every persisted entity identified by a time-ordered UUIDv7 key.
/// </summary>
public interface IEntity
{
    /// <summary>
    /// Gets the unique identifier of the entity (UUIDv7, RFC 9562).
    /// </summary>
    public Guid Id { get; }

    /// <summary>
    /// Assigns a new UUIDv7 identifier when the entity does not have one yet; an existing identifier is never changed.
    /// </summary>
    public void EnsureIdentity();
}
