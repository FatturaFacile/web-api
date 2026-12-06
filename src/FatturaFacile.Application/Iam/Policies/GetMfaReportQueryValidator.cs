// <copyright file="GetMfaReportQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Policies;

/// <summary>
/// Validates <see cref="GetMfaReportQuery"/>.
/// </summary>
public sealed class GetMfaReportQueryValidator : AbstractValidator<GetMfaReportQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetMfaReportQueryValidator"/> class.
    /// </summary>
    public GetMfaReportQueryValidator()
    {
        _ = RuleFor(r => r.Status)
            .Must(s => string.Equals(s, MfaMemberReader.Enrolled, StringComparison.Ordinal) || string.Equals(s, MfaMemberReader.NotEnrolled, StringComparison.Ordinal))
            .When(r => r.Status is not null)
            .WithMessage("The selected status is invalid.")
            .OverridePropertyName("status");
        _ = RuleFor(r => r.Role).MaximumLength(64).OverridePropertyName("role");
        _ = RuleFor(r => r.Search).MaximumLength(120).OverridePropertyName("search");
        _ = RuleFor(r => r.Page).GreaterThanOrEqualTo(1).OverridePropertyName("page");
        _ = RuleFor(r => r.PerPage).InclusiveBetween(5, 100).OverridePropertyName("per_page");
    }
}
