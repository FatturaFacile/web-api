// <copyright file="WebhookSignatureDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>The signature scheme.</summary>
/// <param name="Header">The header.</param>
/// <param name="Format">Its format.</param>
/// <param name="SignedString">What is signed.</param>
/// <param name="Algorithm">The algorithm.</param>
/// <param name="ToleranceSeconds">The age a receiver should reject.</param>
/// <param name="PlainHeader">The header of the plain body signature.</param>
public sealed record WebhookSignatureDto(
    string Header,
    string Format,
    string SignedString,
    string Algorithm,
    int ToleranceSeconds,
    string PlainHeader);
