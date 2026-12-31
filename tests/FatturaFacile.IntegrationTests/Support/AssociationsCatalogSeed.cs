// <copyright file="AssociationsCatalogSeed.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>The identifiers of the seeded certificates and campaign.</summary>
/// <param name="Base">The association seed.</param>
/// <param name="ExpiredId">An expired certificate with a scan.</param>
/// <param name="ExpiringId">A certificate ending soon, without scan.</param>
/// <param name="CampaignId">A campaign without default expense account.</param>
/// <param name="ContactId">The contact of the adult member.</param>
public sealed record AssociationsCatalogSeed(AssociationsSeed Base, Guid ExpiredId, Guid ExpiringId, Guid CampaignId, Guid ContactId);
