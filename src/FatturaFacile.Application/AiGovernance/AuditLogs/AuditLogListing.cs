// <copyright file="AuditLogListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AiGovernance;

namespace FatturaFacile.Application.AiGovernance.AuditLogs;

/// <summary>
/// The columns of the register the grid protocol can sort and filter on.
/// </summary>
public static class AuditLogListing
{
    /// <summary>Gets the columns of the register.</summary>
    public static GridColumnMap<AiAuditLog> Columns { get; } = new GridColumnMap<AiAuditLog>()
        .Add("id", l => l.Id)
        .Add("chain_sequence", l => l.ChainSequence)
        .Add("created_at", l => l.CreatedAt)
        .Add("correlation_id", l => l.CorrelationId)
        .Add("user_id", l => l.UserId)
        .Add("feature_code", l => l.FeatureCode)
        .Add("data_sensitivity_class", l => l.DataSensitivityClass)
        .Add("action_category", l => l.ActionCategory)
        .Add("provider_used", l => l.ProviderUsed)
        .Add("model_used", l => l.ModelUsed)
        .Add("region_code", l => l.RegionCode)
        .Add("is_sovereign_route", l => l.IsSovereignRoute)
        .Add("pii_entities_detected_count", l => l.PiiEntitiesDetectedCount)
        .Add("status", l => l.Status)
        .Add("requires_hitl", l => l.RequiresHitl)
        .Add("hitl_status", l => l.HitlStatus)
        .Add("latency_ms", l => l.LatencyMs);
}
