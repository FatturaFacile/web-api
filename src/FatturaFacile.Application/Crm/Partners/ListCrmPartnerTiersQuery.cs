// <copyright file="ListCrmPartnerTiersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Lists the tiers by rank, or reads one.</summary>
/// <param name="Id">The tier to read.</param>
public sealed record ListCrmPartnerTiersQuery(Guid? Id = null) : IQuery<IReadOnlyList<CrmPartnerTierDto>>;
