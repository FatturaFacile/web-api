// <copyright file="OrgUserChangesInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>What changes of a colleague; absent fields stay.</summary>
/// <param name="Name">The name.</param>
/// <param name="OrgRole">The role.</param>
public sealed record OrgUserChangesInput(string? Name, string? OrgRole)
{
    /// <summary>Gets the language, when sent; null clears it.</summary>
    [JsonConverter(typeof(OptionalStringJsonConverter))]
    public Optional<string?> Locale { get; init; }
}
