// <copyright file="AeoDashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// AEO compliance figures of the last 90 days.
/// </summary>
/// <param name="Score">The compliance score.</param>
/// <param name="AuditsLast90Days">The number of audits.</param>
/// <param name="Matched">The matched audits.</param>
/// <param name="Minor">The minor variances.</param>
/// <param name="Critical">The critical findings.</param>
/// <param name="CertifiedAuthorizations">The authorizations with an AEO status.</param>
public sealed record AeoDashboardDto(
    decimal Score,
    [property: JsonPropertyName("audits_last_90_days")] int AuditsLast90Days,
    int Matched,
    int Minor,
    int Critical,
    IReadOnlyList<AeoCertifiedAuthorizationDto> CertifiedAuthorizations);
