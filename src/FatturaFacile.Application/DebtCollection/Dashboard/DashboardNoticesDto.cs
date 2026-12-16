// <copyright file="DashboardNoticesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Dashboard;

/// <summary>The notices of the last 30 days that were not cancelled.</summary>
/// <param name="Sent">The notices sent or delivered.</param>
/// <param name="Failed">The notices that failed.</param>
/// <param name="Delivered">The notices delivered.</param>
public sealed record DashboardNoticesDto(int Sent, int Failed, int Delivered);
