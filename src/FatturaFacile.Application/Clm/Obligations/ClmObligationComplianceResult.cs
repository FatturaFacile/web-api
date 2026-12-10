// <copyright file="ClmObligationComplianceResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Grid;

namespace FatturaFacile.Application.Clm.Obligations;

/// <summary>
/// The answer of the obligation compliance query: the counters and a page of obligations (or the distinct values of a column).
/// </summary>
/// <param name="Summary">The counters.</param>
/// <param name="Rows">The page of obligations.</param>
public sealed record ClmObligationComplianceResult(ClmObligationSummaryDto Summary, GridResult<ClmObligationRowDto> Rows);
