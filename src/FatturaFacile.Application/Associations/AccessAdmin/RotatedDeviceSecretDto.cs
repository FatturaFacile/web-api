// <copyright file="RotatedDeviceSecretDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.AccessAdmin;

/// <summary>The new secret of a reader, shown only once.</summary>
/// <param name="Secret">The secret.</param>
public sealed record RotatedDeviceSecretDto(
    [property: JsonPropertyName("secret")] string Secret);
