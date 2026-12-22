// <copyright file="EsterometroCountsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Esterometro;

/// <summary>The counters of the dashboard of the self-invoices.</summary>
/// <param name="Total">The self-invoices that are not cancelled.</param>
/// <param name="Overdue">Those past the deadline.</param>
/// <param name="DueSoon">Those due within five days.</param>
/// <param name="Upcoming">Those with a later deadline.</param>
/// <param name="Transmitted">Those transmitted.</param>
/// <param name="Rejected">Those discarded by SDI.</param>
/// <param name="Draft">Those still drafts.</param>
/// <param name="Reconciled">Those posted to the VAT registers.</param>
public sealed record EsterometroCountsDto(int Total, int Overdue, int DueSoon, int Upcoming, int Transmitted, int Rejected, int Draft, int Reconciled);
