// <copyright file="ListCrmTerritoriesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Territories;

/// <summary>Lists the territories by priority, or reads one.</summary>
/// <param name="Id">The territory, or null.</param>
public sealed record ListCrmTerritoriesQuery(Guid? Id = null) : IQuery<IReadOnlyList<CrmTerritoryDto>>;
