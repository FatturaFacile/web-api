// <copyright file="DashboardMembersDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.NonProfit;

/// <summary>The member counts of the dashboard.</summary>
/// <param name="Active">The active members.</param>
/// <param name="Voting">The members that vote.</param>
public sealed record DashboardMembersDto(int Active, int Voting);
