// <copyright file="ListCrmTerritoryAccountsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Territories;

/// <summary>Lists the accounts of a territory.</summary>
/// <param name="Id">The territory.</param>
public sealed record ListCrmTerritoryAccountsQuery(Guid Id) : IQuery<IReadOnlyList<CrmTerritoryAccountDto>>;
