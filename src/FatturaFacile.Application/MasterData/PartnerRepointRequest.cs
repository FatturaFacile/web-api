// <copyright file="PartnerRepointRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterData;

/// <summary>The references of one absorbed partner to move to the survivor.</summary>
/// <param name="SurvivorId">The kept partner.</param>
/// <param name="AbsorbedId">The archived partner.</param>
/// <param name="SurvivorSupplierId">The supplier profile of the survivor.</param>
/// <param name="AbsorbedSupplierId">The supplier profile of the archived partner.</param>
/// <param name="AllowedCompanyIds">The companies the member may change, or null for all.</param>
public sealed record PartnerRepointRequest(
    Guid SurvivorId,
    Guid AbsorbedId,
    Guid? SurvivorSupplierId,
    Guid? AbsorbedSupplierId,
    IReadOnlyList<Guid>? AllowedCompanyIds);
