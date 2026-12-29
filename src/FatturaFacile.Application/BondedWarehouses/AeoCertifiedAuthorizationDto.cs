// <copyright file="AeoCertifiedAuthorizationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// An authorization that holds an AEO status.
/// </summary>
/// <param name="AuthorizationId">The authorization.</param>
/// <param name="AuthorizationCode">Its code.</param>
/// <param name="AeoStatus">The AEO status.</param>
/// <param name="AeoCertificateNumber">The certificate number.</param>
/// <param name="AeoNextAuditDate">The next audit date.</param>
/// <param name="AuditOverdue">Whether the next audit date has passed.</param>
public sealed record AeoCertifiedAuthorizationDto(
    Guid AuthorizationId,
    string AuthorizationCode,
    string AeoStatus,
    string? AeoCertificateNumber,
    DateOnly? AeoNextAuditDate,
    bool AuditOverdue);
