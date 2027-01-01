// <copyright file="CrmTerritoryAccountRefDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Territories;

/// <summary>An account of a territory.</summary>
/// <param name="Id">The id.</param>
/// <param name="Name">The name.</param>
/// <param name="AccountNumber">The number.</param>
/// <param name="Industry">The industry.</param>
/// <param name="Tier">The tier.</param>
public sealed record CrmTerritoryAccountRefDto(Guid Id, string Name, string AccountNumber, string? Industry, string Tier);
