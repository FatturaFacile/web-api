// <copyright file="TrustListDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ElectronicSignature;

namespace FatturaFacile.Infrastructure.ElectronicSignature;

/// <summary>What was read from one trusted list document.</summary>
/// <param name="Certificates">The certificates of the qualified trust services that are in force.</param>
/// <param name="Pointers">The addresses of the other lists it points to.</param>
public sealed record TrustListDocument(IReadOnlyList<TrustListCertificate> Certificates, IReadOnlyList<Uri> Pointers);
