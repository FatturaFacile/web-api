// <copyright file="KpiSummaryTenantDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Dashboard;

/// <summary>
/// The company the dashboard figures belong to.
/// </summary>
/// <param name="Id">The company identifier.</param>
/// <param name="Name">The company name.</param>
/// <param name="Country">The country of the company.</param>
/// <param name="Currency">The default currency of the company.</param>
public sealed record KpiSummaryTenantDto(Guid Id, string Name, string Country, string Currency);
