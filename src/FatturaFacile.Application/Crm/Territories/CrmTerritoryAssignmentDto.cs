// <copyright file="CrmTerritoryAssignmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Territories;

/// <summary>The outcome of assigning accounts by the territory criteria.</summary>
/// <param name="Assigned">The accounts matching a territory.</param>
/// <param name="Unmatched">The accounts matching none.</param>
/// <param name="KeptManual">The accounts placed by hand and left there.</param>
public sealed record CrmTerritoryAssignmentDto(int Assigned, int Unmatched, int KeptManual);
