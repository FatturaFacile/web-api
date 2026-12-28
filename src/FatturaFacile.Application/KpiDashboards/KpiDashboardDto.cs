// <copyright file="KpiDashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>A cockpit without its widgets.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="RoleCode">The role.</param>
/// <param name="TitleKey">The translation key of the title.</param>
/// <param name="CustomTitle">The title typed by the member.</param>
/// <param name="LayoutGrid">The grid.</param>
/// <param name="RefreshIntervalSeconds">The reload interval.</param>
/// <param name="IsSystemDefault">Whether it is preconfigured.</param>
/// <param name="Version">The layout version.</param>
public sealed record KpiDashboardDto(Guid Id, string RoleCode, string? TitleKey, string? CustomTitle, KpiGridDto LayoutGrid, int RefreshIntervalSeconds, bool IsSystemDefault, int Version);
