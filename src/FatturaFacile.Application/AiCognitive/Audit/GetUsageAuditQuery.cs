// <copyright file="GetUsageAuditQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiCognitive.Audit;

/// <summary>
/// Token and cost telemetry by provider and the immutable audit trail of a period, with an optional verification of the hash chain
/// (Laravel "GetAiUsageAndAuditQuery"). The period is the current month when not stated.
/// </summary>
/// <param name="Grid">The grid request of the audit trail.</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="EventType">The kind of audit event to list.</param>
/// <param name="VerifyChain">"true" or "1" to verify the hash chain.</param>
public sealed record GetUsageAuditQuery(GridRequest Grid, string? From, string? To, string? EventType, string? VerifyChain) : IQuery<UsageAuditListing>;
