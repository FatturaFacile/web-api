// <copyright file="CustomsSubmissionResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Gateways;

/// <summary>What a customs channel answered to a declaration.</summary>
/// <param name="IsAccepted">Whether customs accepted it.</param>
/// <param name="Response">The answer as received.</param>
/// <param name="Mrn">The movement reference number.</param>
/// <param name="Version">The version of the number.</param>
/// <param name="RejectionReason">Why it was rejected.</param>
public sealed record CustomsSubmissionResult(bool IsAccepted, string Response, string? Mrn = null, int? Version = null, string? RejectionReason = null);
