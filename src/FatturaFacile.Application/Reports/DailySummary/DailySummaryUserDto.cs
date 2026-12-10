// <copyright file="DailySummaryUserDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Reports.DailySummary;

/// <summary>
/// The recipient of a daily summary.
/// </summary>
/// <param name="Id">The user.</param>
/// <param name="Name">The display name.</param>
/// <param name="Email">The e-mail address.</param>
public sealed record DailySummaryUserDto(Guid Id, string Name, string Email);
