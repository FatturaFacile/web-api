// <copyright file="ListScimLogsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Validates <see cref="ListScimLogsQuery"/>.
/// </summary>
public sealed class ListScimLogsQueryValidator : AbstractValidator<ListScimLogsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListScimLogsQueryValidator"/> class.
    /// </summary>
    public ListScimLogsQueryValidator()
    {
        _ = RuleFor(r => r.Resource)
            .Must(v => ScimLogStatuses.Resources.Contains(v, StringComparer.Ordinal))
            .When(r => r.Resource is not null)
            .WithMessage("The selected resource is invalid.")
            .OverridePropertyName("resource");
        _ = RuleFor(r => r.Status)
            .Must(v => string.Equals(v, ScimLogStatuses.Success, StringComparison.Ordinal) || string.Equals(v, ScimLogStatuses.Failure, StringComparison.Ordinal))
            .When(r => r.Status is not null)
            .WithMessage("The selected status is invalid.")
            .OverridePropertyName("status");
        _ = RuleFor(r => r.Operation)
            .Must(v => ScimLogStatuses.Operations.Contains(v, StringComparer.Ordinal))
            .When(r => r.Operation is not null)
            .WithMessage("The selected operation is invalid.")
            .OverridePropertyName("operation");
        _ = RuleFor(r => r.Page).GreaterThanOrEqualTo(1).OverridePropertyName("page");
        _ = RuleFor(r => r.PerPage).InclusiveBetween(5, 100).OverridePropertyName("per_page");
    }
}
