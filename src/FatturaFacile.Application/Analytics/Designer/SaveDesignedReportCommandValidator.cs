// <copyright file="SaveDesignedReportCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.RegularExpressions;
using FluentValidation;

namespace FatturaFacile.Application.Analytics.Designer;

/// <summary>Checks the name and the sharing of a designed report; the definition is checked by the planner.</summary>
public sealed partial class SaveDesignedReportCommandValidator : AbstractValidator<SaveDesignedReportCommand>
{
    private const int MaxRoles = 20;

    private const int MaxUsers = 50;

    /// <summary>Initializes a new instance of the <see cref="SaveDesignedReportCommandValidator"/> class.</summary>
    public SaveDesignedReportCommandValidator()
    {
        _ = RuleFor(c => c.Name).NotEmpty().MaximumLength(150);
        _ = RuleFor(c => c.Description).MaximumLength(2000);
        _ = RuleFor(c => c.Document.Dataset).NotEmpty().OverridePropertyName("dataset");
        _ = RuleFor(c => c.Document.Spec)
            .Must(v => v is { ValueKind: JsonValueKind.Object })
            .OverridePropertyName("spec")
            .WithMessage("The specification is required.");
        _ = RuleFor(c => c.Visibility)
            .Must(v => v is null || ReportVisibilities.All.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected visibility is invalid.");
        _ = RuleFor(c => c.SharedRoleIds)
            .Must(v => v is null || (v.Count <= MaxRoles && new HashSet<string>(v, StringComparer.Ordinal).Count == v.Count && v.All(r => r is not null && RolePattern.IsMatch(r))))
            .WithMessage("The selected roles are invalid.");
        _ = RuleFor(c => c.SharedRoleIds)
            .Must(v => v is { Count: > 0 })
            .When(c => string.Equals(c.Visibility, ReportVisibilities.RoleShared, StringComparison.Ordinal))
            .WithMessage("Choose at least one role.");
        _ = RuleFor(c => c.SharedWith)
            .Must(v => v is null || (v.Count <= MaxUsers && new HashSet<string>(v, StringComparer.OrdinalIgnoreCase).Count == v.Count && v.All(u => Guid.TryParse(u, out _))))
            .WithMessage("The selected users are invalid.");
    }

    [GeneratedRegex(@"\A[a-z][a-z0-9_]{1,39}\z", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex RolePattern { get; }
}
