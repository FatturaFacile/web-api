// <copyright file="LeaseMaturitySectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaseAccounting.Reports;

/// <summary>The leases of one currency.</summary>
/// <param name="Currency">The currency.</param>
/// <param name="Leases">The measured leases.</param>
/// <param name="Totals">Their sums.</param>
/// <param name="ExemptCommitments">The remaining payments of the exempt leases.</param>
public sealed record LeaseMaturitySectionDto(string Currency, IReadOnlyList<LeaseMaturityRowDto> Leases, LeaseMaturityTotalsDto Totals, LeaseBucketsDto ExemptCommitments);
