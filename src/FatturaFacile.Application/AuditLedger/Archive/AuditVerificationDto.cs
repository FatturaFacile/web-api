// <copyright file="AuditVerificationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AuditLedger.Integrity;

namespace FatturaFacile.Application.AuditLedger.Archive;

/// <summary>
/// The verification of an archived chain.
/// </summary>
/// <param name="Outcome">"valid", "broken_at" or "missing_range".</param>
/// <param name="VerifiedEntries">The entries that verified.</param>
/// <param name="BrokenAtSequence">The first sequence that does not verify.</param>
/// <param name="MissingRange">The missing range.</param>
/// <param name="Message">What is wrong.</param>
public sealed record AuditVerificationDto(string Outcome, long VerifiedEntries, long? BrokenAtSequence, AuditMissingRangeDto? MissingRange, string? Message);
