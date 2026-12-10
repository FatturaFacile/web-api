// <copyright file="DailySummaryTenantDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Reports.DailySummary;

/// <summary>
/// The company a daily summary is about.
/// </summary>
/// <param name="Id">The company.</param>
/// <param name="Name">The trade name.</param>
/// <param name="LegalName">The legal name.</param>
/// <param name="Country">The country code.</param>
public sealed record DailySummaryTenantDto(Guid Id, string Name, string LegalName, string Country);
