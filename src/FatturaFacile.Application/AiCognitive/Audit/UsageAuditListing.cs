// <copyright file="UsageAuditListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AiCognitive;

namespace FatturaFacile.Application.AiCognitive.Audit;

/// <summary>
/// The answer of the usage and audit view: the period, the telemetry, the optional verification of the hash chain and the page of the
/// audit trail (or the distinct values of one of its columns).
/// </summary>
/// <param name="Period">The period.</param>
/// <param name="Usage">The token and cost telemetry.</param>
/// <param name="Chain">The verification of the chain, when it was asked for.</param>
/// <param name="Audit">The grid result of the audit trail.</param>
public sealed record UsageAuditListing(AuditPeriodDto Period, UsageSummaryDto Usage, AiAuditChainResult? Chain, GridResult<AuditEntryDto> Audit);
