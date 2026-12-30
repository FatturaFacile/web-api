// <copyright file="RedactStoredResponseAttribute.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Idempotency;

/// <summary>
/// Marks an action whose response carries a secret shown once: the idempotency store keeps the response with that
/// property of "data" emptied, so that the secret is never persisted and a replay does not repeat it.
/// </summary>
/// <param name="property">The property of "data".</param>
[AttributeUsage(AttributeTargets.Method)]
public sealed class RedactStoredResponseAttribute(string property) : Attribute
{
    /// <summary>Gets the property of "data".</summary>
    public string Property { get; } = property;
}
