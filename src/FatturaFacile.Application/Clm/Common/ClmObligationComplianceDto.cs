// <copyright file="ClmObligationComplianceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Clm.Common;

/// <summary>
/// The payload of the obligation compliance dashboard: the counters and the page of obligations.
/// </summary>
/// <param name="Summary">The counters.</param>
/// <param name="Items">The obligations of the page.</param>
public sealed record ClmObligationComplianceDto(ClmObligationSummaryDto Summary, IReadOnlyList<ClmObligationRowDto> Items);
