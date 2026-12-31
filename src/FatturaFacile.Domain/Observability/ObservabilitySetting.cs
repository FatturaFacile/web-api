// <copyright file="ObservabilitySetting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Observability;

/// <summary>A platform-wide observability setting (table "observability_settings").</summary>
public sealed class ObservabilitySetting : IEntity
{
    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; } = Guid.CreateVersion7();

    /// <summary>Gets or sets the key.</summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>Gets or sets the value as JSON.</summary>
    public string ValueJson { get; set; } = "{}";

    /// <summary>Gets or sets the instant of the last change (UTC).</summary>
    public DateTime UpdatedAt { get; set; }

    /// <inheritdoc/>
    public void EnsureIdentity()
    {
        if (Id == Guid.Empty)
        {
            Id = Guid.CreateVersion7();
        }
    }
}
