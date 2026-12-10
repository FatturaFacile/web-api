// <copyright file="DailySummaryContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Reports.DailySummary;

/// <summary>
/// What a section of the daily summary is built for.
/// </summary>
/// <param name="TenantId">The company.</param>
/// <param name="UserId">The recipient.</param>
/// <param name="Locale">The language of the report.</param>
/// <param name="LocalNow">The current time in the time zone of the company.</param>
/// <param name="Currency">The currency of the company.</param>
public sealed record DailySummaryContext(Guid TenantId, Guid UserId, string Locale, DateTimeOffset LocalNow, string Currency);
