// <copyright file="ListTenantAccessRequestsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FluentValidation;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Validates <see cref="ListTenantAccessRequestsQuery"/>.
/// </summary>
public sealed class ListTenantAccessRequestsQueryValidator : AbstractValidator<ListTenantAccessRequestsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListTenantAccessRequestsQueryValidator"/> class.
    /// </summary>
    public ListTenantAccessRequestsQueryValidator()
    {
        _ = RuleFor(q => q.Status)
            .Must(status => TenantAccessRequestStatuses.All.Contains(status, StringComparer.Ordinal))
            .WithMessage("The selected status is invalid.")
            .When(q => q.Status is not null)
            .OverridePropertyName("status");
        _ = RuleFor(q => q.PerPage)
            .InclusiveBetween(5, 100).WithMessage("The per page field must be between 5 and 100.")
            .When(q => q.PerPage is not null)
            .OverridePropertyName("per_page");
    }
}
