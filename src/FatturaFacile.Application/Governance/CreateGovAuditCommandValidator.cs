// <copyright file="CreateGovAuditCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FluentValidation;

namespace FatturaFacile.Application.Governance;

/// <summary>Validates <see cref="CreateGovAuditCommand"/>.</summary>
public sealed class CreateGovAuditCommandValidator : AbstractValidator<CreateGovAuditCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateGovAuditCommandValidator"/> class.</summary>
    public CreateGovAuditCommandValidator()
    {
        _ = RuleFor(c => c.Input.Title).NotEmpty().MaximumLength(GovRisk.TitleMaxLength).OverridePropertyName("title");
        _ = RuleFor(c => c.Input.AuditType).Must(v => v is not null && GovAuditTypes.All.Contains(v, StringComparer.Ordinal))
            .WithMessage("Unsupported audit type.").OverridePropertyName("audit_type");
        _ = RuleFor(c => c.Input.Scope).NotEmpty().MaximumLength(GovRisk.TextMaxLength).OverridePropertyName("scope");
        _ = RuleFor(c => c.Input.LeadAuditorId).NotNull().OverridePropertyName("lead_auditor_id");
        _ = RuleFor(c => c.Input.PlannedStart).NotNull().OverridePropertyName("planned_start");
        _ = RuleFor(c => c.Input.PlannedEnd).NotNull().OverridePropertyName("planned_end");
        _ = RuleFor(c => c.Input.Objectives).MaximumLength(GovRisk.TextMaxLength).OverridePropertyName("objectives");
        _ = RuleFor(c => c.Input.TeamMemberIds)
            .Must(v => v is null || (v.Count <= GovAuditLimits.TeamMaxSize && v.Distinct().Take(v.Count + 1).Count() == v.Count))
            .WithMessage("The team has at most 30 different members.").OverridePropertyName("team_member_ids");
        _ = RuleFor(c => c.Input.Conclusion).MaximumLength(GovAuditLimits.ConclusionMaxLength).OverridePropertyName("conclusion");
        _ = RuleFor(c => c.Input.PlannedEnd).GreaterThanOrEqualTo(c => c.Input.PlannedStart).OverridePropertyName("planned_end")
            .When(c => c.Input.PlannedStart is not null && c.Input.PlannedEnd is not null);
    }
}
