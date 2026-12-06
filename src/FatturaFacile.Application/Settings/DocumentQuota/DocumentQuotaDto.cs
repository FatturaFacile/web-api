// <copyright file="DocumentQuotaDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Settings.DocumentQuota;

/// <summary>
/// The document quota of the active tenant for a year. Points are decimal strings with one decimal, like Laravel's
/// bcmath results.
/// </summary>
/// <param name="Enabled">Whether a limit is set.</param>
/// <param name="Limit">The limit in points, or <see langword="null"/> when the quota is not enforced.</param>
/// <param name="Used">The points used in the year.</param>
/// <param name="Remaining">The points left (negative once exceeded), or <see langword="null"/> without a limit.</param>
/// <param name="Year">The calendar year.</param>
public sealed record DocumentQuotaDto(bool Enabled, string? Limit, string Used, string? Remaining, int Year);
