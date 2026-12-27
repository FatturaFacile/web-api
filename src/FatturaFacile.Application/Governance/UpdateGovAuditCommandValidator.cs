// <copyright file="UpdateGovAuditCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FluentValidation;

namespace FatturaFacile.Application.Governance;

/// <summary>Validates <see cref="UpdateGovAuditCommand"/>.</summary>
public sealed class UpdateGovAuditCommandValidator : AbstractValidator<UpdateGovAuditCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateGovAuditCommandValidator"/> class.</summary>
    public UpdateGovAuditCommandValidator()
    {
        _ = RuleFor(c => c.Input.Title).NotEmpty().MaximumLength(GovRisk.TitleMaxLength).OverridePropertyName("title").When(c => c.Input.TitleSent);
        _ = RuleFor(c => c.Input.AuditType).Must(v => v is not null && GovAuditTypes.All.Contains(v, StringComparer.Ordinal))
            .WithMessage("Unsupported audit type.").OverridePropertyName("audit_type").When(c => c.Input.AuditTypeSent);
        _ = RuleFor(c => c.Input.Scope).NotEmpty().MaximumLength(GovRisk.TextMaxLength).OverridePropertyName("scope").When(c => c.Input.ScopeSent);
        _ = RuleFor(c => c.Input.LeadAuditorId).NotNull().OverridePropertyName("lead_auditor_id").When(c => c.Input.LeadAuditorIdSent);
        _ = RuleFor(c => c.Input.PlannedStart).NotNull().OverridePropertyName("planned_start").When(c => c.Input.PlannedStartSent);
        _ = RuleFor(c => c.Input.PlannedEnd).NotNull().OverridePropertyName("planned_end").When(c => c.Input.PlannedEndSent);
        _ = RuleFor(c => c.Input.Objectives).MaximumLength(GovRisk.TextMaxLength).OverridePropertyName("objectives");
        _ = RuleFor(c => c.Input.TeamMemberIds)
            .Must(v => v is null || (v.Count <= GovAuditLimits.TeamMaxSize && v.Distinct().Take(v.Count + 1).Count() == v.Count))
            .WithMessage("The team has at most 30 different members.").OverridePropertyName("team_member_ids");
        _ = RuleFor(c => c.Input.Conclusion).MaximumLength(GovAuditLimits.ConclusionMaxLength).OverridePropertyName("conclusion");
    }
}
