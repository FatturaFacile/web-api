// <copyright file="AiUsageAuditDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiCognitive;

namespace FatturaFacile.Application.AiCognitive.Audit;

/// <summary>
/// The data of the usage and audit answer: token and cost telemetry by provider and the immutable audit trail of a period (GeBüV /
/// Olico, EU AI Act transparency).
/// </summary>
/// <param name="Period">The period.</param>
/// <param name="Usage">The token and cost telemetry.</param>
/// <param name="Chain">The verification of the chain, when it was asked for.</param>
/// <param name="Audit">The page of the audit trail, the newest first.</param>
public sealed record AiUsageAuditDto(AuditPeriodDto Period, UsageSummaryDto Usage, AiAuditChainResult? Chain, IReadOnlyList<AuditEntryDto> Audit);
