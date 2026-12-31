// <copyright file="SaveAlertRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Observability;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Observability;

/// <summary>Validates <see cref="SaveAlertRuleCommand"/>.</summary>
public sealed class SaveAlertRuleCommandValidator : AbstractValidator<SaveAlertRuleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveAlertRuleCommandValidator"/> class.</summary>
    /// <param name="runbooks">The runbooks.</param>
    /// <param name="tenants">The companies.</param>
    public SaveAlertRuleCommandValidator(IRepository<Runbook> runbooks, IRepository<Tenant> tenants)
    {
        _ = RuleFor(c => c.Name).NotEmpty().MaximumLength(160).OverridePropertyName("name");
        _ = RuleFor(c => c.Metric).Must(v => AlertMetrics.All.Contains(v, StringComparer.Ordinal)).WithMessage("The metric is not supported.").OverridePropertyName("metric");
        _ = RuleFor(c => c.Component).Must(v => v is null || StatusComponents.All.Contains(v, StringComparer.Ordinal))
            .WithMessage("The status component does not exist.").OverridePropertyName("component");
        _ = RuleFor(c => c.Operator).Must(v => AlertOperators.All.Contains(v, StringComparer.Ordinal)).WithMessage("The operator is not supported.").OverridePropertyName("operator");
        _ = RuleFor(c => c.Threshold).NotNull().InclusiveBetween(0, 1_000_000_000).OverridePropertyName("threshold");
        _ = RuleFor(c => c.WindowMinutes).NotNull().InclusiveBetween(1, 1440).OverridePropertyName("window_minutes");
        _ = RuleFor(c => c.Severity).Must(v => AlertSeverities.All.Contains(v, StringComparer.Ordinal)).WithMessage("The severity is not supported.").OverridePropertyName("severity");
        _ = RuleFor(c => c.CooldownMinutes).NotNull().InclusiveBetween(0, 10_080).OverridePropertyName("cooldown_minutes");
        _ = RuleFor(c => c.ConsecutiveBreaches).InclusiveBetween(1, 60).OverridePropertyName("consecutive_breaches");
        _ = RuleFor(c => c.RunbookId)
            .MustAsync(async (id, token) => id is null || await runbooks.AnyAsync(r => r.Id == id, token).ConfigureAwait(false))
            .WithMessage("The runbook does not exist.").OverridePropertyName("runbook_id");
        _ = RuleFor(c => c.TenantId)
            .MustAsync(async (id, token) => id is null || await tenants.AnyAsync(t => t.Id == id, token).ConfigureAwait(false))
            .WithMessage("The company does not exist.").OverridePropertyName("tenant_id");
        _ = RuleFor(c => c.TenantId).Null().When(c => !AlertMetrics.IsTenantScopable(c.Metric))
            .WithMessage("This metric is platform-wide and cannot be limited to one company.").OverridePropertyName("tenant_id");
        _ = RuleFor(c => c.Channels).Must(c => c is null || c.Count <= 10).WithMessage("A rule has at most 10 channels.").OverridePropertyName("channels");
        _ = RuleForEach(c => c.Channels).Must(c => c is not null && AlertChannelTypes.All.Contains(c.Type, StringComparer.Ordinal))
            .WithMessage("The channel type must be webhook, slack or teams.").OverridePropertyName("channels");
        _ = RuleForEach(c => c.Channels).Must(c => c?.Target is { Length: <= 500 } target && WebhookTarget.IsAllowed(target))
            .WithMessage("The target must be a public HTTPS address.").OverridePropertyName("channels");
    }
}
