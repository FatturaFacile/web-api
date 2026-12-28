// <copyright file="IssuedApiKeyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Integrations;

/// <summary>A new API key with its token, returned only by the call that creates it.</summary>
public sealed record IssuedApiKeyDto : ApiKeyDto
{
    /// <summary>Gets the token.</summary>
    public string? Token { get; init; }

    /// <summary>Gets the key a rotation replaced.</summary>
    public Guid? Replaces { get; init; }
}
