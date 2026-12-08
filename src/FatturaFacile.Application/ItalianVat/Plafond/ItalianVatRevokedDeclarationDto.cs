// <copyright file="ItalianVatRevokedDeclarationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Plafond;

/// <summary>
/// A revoked declaration of intent.
/// </summary>
/// <param name="Id">The declaration.</param>
/// <param name="ProtocolNumber">The protocol number.</param>
/// <param name="RevokedAt">The revocation time (ISO 8601).</param>
/// <param name="RevocationReason">The reason.</param>
public sealed record ItalianVatRevokedDeclarationDto(Guid Id, string ProtocolNumber, string RevokedAt, string? RevocationReason);
