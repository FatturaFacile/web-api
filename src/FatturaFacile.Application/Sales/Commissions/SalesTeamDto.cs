// <copyright file="SalesTeamDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// A sales team, as the invoicing API returns it.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Name">The team name.</param>
/// <param name="CreatedAt">The creation time.</param>
public sealed record SalesTeamDto(Guid Id, string Name, DateTime? CreatedAt);
