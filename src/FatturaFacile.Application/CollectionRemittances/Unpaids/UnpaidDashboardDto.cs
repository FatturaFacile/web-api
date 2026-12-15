// <copyright file="UnpaidDashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollectionRemittances.Unpaids;

/// <summary>The unpaid dashboard.</summary>
/// <param name="Kpis">The figures.</param>
/// <param name="Reasons">The breakdown by reason.</param>
/// <param name="Returns">A page of returns, newest first.</param>
/// <param name="CurrentPage">The page.</param>
/// <param name="PerPage">The page size.</param>
/// <param name="Total">The number of returns.</param>
/// <param name="LastPage">The last page.</param>
public sealed record UnpaidDashboardDto(UnpaidKpisDto Kpis, IReadOnlyList<UnpaidReasonDto> Reasons, IReadOnlyList<UnpaidReturnDto> Returns, int CurrentPage, int PerPage, int Total, int LastPage);
