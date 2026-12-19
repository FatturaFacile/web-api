// <copyright file="TrustListCertificate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>A certificate a trusted list gives to a trust service.</summary>
/// <param name="Der">The certificate, DER encoded.</param>
/// <param name="ServiceType">The kind of trust service, as the list states it.</param>
/// <param name="ProviderName">The trust service provider.</param>
public sealed record TrustListCertificate(ReadOnlyMemory<byte> Der, string? ServiceType, string? ProviderName);
