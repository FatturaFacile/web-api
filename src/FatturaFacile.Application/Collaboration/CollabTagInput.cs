// <copyright file="CollabTagInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Collaboration;

/// <summary>A tag to create or change. A change keeps the members that were not sent.</summary>
public sealed class CollabTagInput
{
    /// <summary>Gets or sets the name.</summary>
    public string? Name
    {
        get;
        set => (field, NameSent) = (value, true);
    }

    /// <summary>Gets or sets the colour, "#rrggbb"; null removes it.</summary>
    public string? Color
    {
        get;
        set => (field, ColorSent) = (value, true);
    }

    /// <summary>Gets a value indicating whether the name was sent.</summary>
    [JsonIgnore]
    public bool NameSent { get; private set; }

    /// <summary>Gets a value indicating whether the colour was sent.</summary>
    [JsonIgnore]
    public bool ColorSent { get; private set; }
}
