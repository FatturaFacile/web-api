// <copyright file="SaveRunbookCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Observability;

/// <summary>Validates <see cref="SaveRunbookCommand"/>.</summary>
public sealed class SaveRunbookCommandValidator : AbstractValidator<SaveRunbookCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveRunbookCommandValidator"/> class.</summary>
    /// <param name="tenants">The companies.</param>
    public SaveRunbookCommandValidator(IRepository<Tenant> tenants)
    {
        _ = RuleFor(c => c.Title).NotEmpty().MaximumLength(160).OverridePropertyName("title");
        _ = RuleFor(c => c.Summary).MaximumLength(2000).OverridePropertyName("summary");
        _ = RuleFor(c => c.TenantId)
            .MustAsync(async (id, token) => id is null || await tenants.AnyAsync(t => t.Id == id, token).ConfigureAwait(false))
            .WithMessage("The company does not exist.").OverridePropertyName("tenant_id");
        _ = RuleFor(c => c.Steps).Must(v => v is { Count: > 0 and <= 50 }).WithMessage("A runbook has between 1 and 50 steps.").OverridePropertyName("steps");
        _ = RuleForEach(c => c.Steps).Must(s => s is { Title.Length: > 0 and <= 200 } && (s.Detail?.Length ?? 0) <= 4000)
            .WithMessage("A step needs a title of at most 200 characters and a detail of at most 4000.").OverridePropertyName("steps");
        _ = RuleFor(c => c.Diagnostics).Must(v => v is null || v.Count <= 30).WithMessage("A runbook has at most 30 diagnostics.").OverridePropertyName("diagnostics");
        _ = RuleForEach(c => c.Diagnostics).Must(d => d is { Label.Length: > 0 and <= 200 } && (d.Command?.Length ?? 0) <= 1000)
            .WithMessage("A diagnostic needs a label of at most 200 characters and a command of at most 1000.").OverridePropertyName("diagnostics");
        _ = RuleFor(c => c.Escalation).Must(v => v is null || v.Count <= 10).WithMessage("A runbook has at most 10 escalation levels.").OverridePropertyName("escalation");
        _ = RuleForEach(c => c.Escalation)
            .Must(e => e is { Level: >= 1 and <= 10, Contact.Length: > 0 and <= 200, AfterMinutes: >= 0 and <= 10_080 })
            .WithMessage("An escalation level needs a level from 1 to 10, a contact and the minutes after which it applies.").OverridePropertyName("escalation");
        _ = RuleFor(c => c.Oncall).Must(IsValid).WithMessage("The on-call data is not valid.").OverridePropertyName("oncall");
    }

    private static bool IsValid(OncallDto? oncall) =>
        oncall is null || (HasValidSchedule(oncall) && HasValidMembers(oncall.Members));

    private static bool HasValidSchedule(OncallDto oncall) =>
        (oncall.Rotation?.Length ?? 0) <= 200
        && (oncall.Handoff?.Length ?? 0) <= 200
        && (string.IsNullOrEmpty(oncall.Timezone) || TimeZoneInfo.TryFindSystemTimeZoneById(oncall.Timezone, out _));

    private static bool HasValidMembers(IReadOnlyList<OncallMemberDto>? members) =>
        members is null || (members.Count <= 30 && members.All(m => m is { Name.Length: > 0 and <= 160 } && (m.Contact?.Length ?? 0) <= 200));
}
