// <copyright file="NonProfitDashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.NonProfit;

/// <summary>Members, dues, funds and donations of a year.</summary>
/// <param name="Year">The year.</param>
/// <param name="Jurisdiction">The jurisdiction.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Members">The member counts.</param>
/// <param name="Dues">The dues of the fee campaigns.</param>
/// <param name="Funds">The fund balances.</param>
/// <param name="Donations">The donation totals.</param>
public sealed record NonProfitDashboardDto(
    int Year,
    string Jurisdiction,
    string Currency,
    DashboardMembersDto Members,
    DashboardDuesDto Dues,
    DashboardFundsDto Funds,
    DashboardDonationsDto Donations);
