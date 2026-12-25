// <copyright file="DueCalendarTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics;

/// <summary>Sums of the entries, in document amounts.</summary>
/// <param name="ToCollect">To collect.</param>
/// <param name="ToPay">To pay.</param>
/// <param name="Balance">Collect minus pay.</param>
public sealed record DueCalendarTotalsDto(string ToCollect, string ToPay, string Balance);
