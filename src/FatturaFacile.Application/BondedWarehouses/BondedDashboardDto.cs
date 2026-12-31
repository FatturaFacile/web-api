// <copyright file="BondedDashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// The overview of the module.
/// </summary>
/// <param name="Authorizations">Authorization counts.</param>
/// <param name="Cgu">Guarantee per currency.</param>
/// <param name="ExpiringAuthorizations">Authorizations expiring soon.</param>
/// <param name="OpenLots">Lots with a balance.</param>
/// <param name="UsualHandlingInProgress">Lots under usual handling.</param>
/// <param name="AeoComplianceScore">Score of the AEO audits of the last 90 days.</param>
/// <param name="Plafond">Guarantee per authorization.</param>
public sealed record BondedDashboardDto(
    AuthorizationCountsDto Authorizations,
    IReadOnlyList<CguCurrencyDto> Cgu,
    IReadOnlyList<ExpiringAuthorizationDto> ExpiringAuthorizations,
    int OpenLots,
    int UsualHandlingInProgress,
    decimal AeoComplianceScore,
    IReadOnlyList<PlafondDto> Plafond);
