// <copyright file="SignatureWebhookResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>The answer to a provider callback.</summary>
public sealed class SignatureWebhookResultDto
{
    /// <summary>Gets a value indicating whether the callback was accepted.</summary>
    public bool Received { get; init; }
}
