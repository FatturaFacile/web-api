// <copyright file="ChannelInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Communication;

/// <summary>A channel configuration sent by a client.</summary>
public sealed class ChannelInput
{
    /// <summary>Gets the driver.</summary>
    public string? Driver { get; init; }

    /// <summary>Gets a value indicating whether messages may leave; absent means yes.</summary>
    public bool? IsEnabled { get; init; }

    /// <summary>Gets the credentials to change: a value replaces, null or empty removes, an absent key is kept.</summary>
    public IReadOnlyDictionary<string, JsonElement>? Credentials { get; init; }
}
