// <copyright file="UpdateProfilerSettingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Observability;

/// <summary>Validates <see cref="UpdateProfilerSettingsCommand"/>.</summary>
public sealed class UpdateProfilerSettingsCommandValidator : AbstractValidator<UpdateProfilerSettingsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateProfilerSettingsCommandValidator"/> class.</summary>
    public UpdateProfilerSettingsCommandValidator()
    {
        _ = RuleFor(c => c.SlowQueryThresholdMs).InclusiveBetween(1, 600_000).OverridePropertyName("slow_query_threshold_ms");
        _ = RuleFor(c => c.NPlusOneThreshold).InclusiveBetween(2, 10_000).OverridePropertyName("n_plus_one_threshold");
        _ = RuleFor(c => c.AlertEndpointP95Ms).InclusiveBetween(1, 600_000).OverridePropertyName("alert_endpoint_p95_ms");
        _ = RuleFor(c => c.AlertTenantSharePct).InclusiveBetween(1, 100).OverridePropertyName("alert_tenant_share_pct");
        _ = RuleFor(c => c.AlertConnectorLatencyMs).InclusiveBetween(1, 600_000).OverridePropertyName("alert_connector_latency_ms");
        _ = RuleFor(c => c.RetentionDays).InclusiveBetween(1, 365).OverridePropertyName("retention_days");
    }
}
