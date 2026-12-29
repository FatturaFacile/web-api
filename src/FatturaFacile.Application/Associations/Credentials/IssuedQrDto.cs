// <copyright file="IssuedQrDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Credentials;

/// <summary>A newly issued QR.</summary>
/// <param name="CredentialId">The credential.</param>
/// <param name="ExpiresAt">When it stops working.</param>
public sealed record IssuedQrDto(
    [property: JsonPropertyName("credential_id")] Guid CredentialId,
    [property: JsonPropertyName("expires_at")] DateTime? ExpiresAt);
