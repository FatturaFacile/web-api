// <copyright file="RecipientDashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>The dashboard: the rows and their totals.</summary>
/// <param name="Rows">The recipients.</param>
/// <param name="Year">The year of the figures.</param>
/// <param name="WithAlerts">The number of recipients with alerts.</param>
/// <param name="YtdGrossEur">The euro total of the year.</param>
/// <param name="YtdGrossChf">The franc total of the year.</param>
/// <param name="PendingInl">The number of occasional workers without a valid INL communication.</param>
public sealed record RecipientDashboardDto(
    IReadOnlyList<RecipientDashboardRowDto> Rows,
    int Year,
    int WithAlerts,
    decimal YtdGrossEur,
    decimal YtdGrossChf,
    int PendingInl);
