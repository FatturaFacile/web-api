// <copyright file="PlatformReceipt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// A receipt reported by a Swiss platform.
/// </summary>
/// <param name="Type">The receipt type.</param>
/// <param name="IssuedAt">Issue instant, UTC.</param>
/// <param name="Token">Proof token.</param>
/// <param name="Reference">Message the receipt refers to.</param>
public sealed record PlatformReceipt(string Type, DateTime? IssuedAt, string? Token, string? Reference);
