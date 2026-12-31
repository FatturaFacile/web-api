// <copyright file="ListIncidentsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Observability;
using FluentValidation;

namespace FatturaFacile.Application.Observability;

/// <summary>Validates <see cref="ListIncidentsQuery"/>.</summary>
public sealed class ListIncidentsQueryValidator : AbstractValidator<ListIncidentsQuery>
{
    private static readonly string[] Statuses = [IncidentStatuses.Active, IncidentStatuses.Open, IncidentStatuses.Acknowledged, IncidentStatuses.Resolved];

    /// <summary>Initializes a new instance of the <see cref="ListIncidentsQueryValidator"/> class.</summary>
    public ListIncidentsQueryValidator()
    {
        _ = RuleFor(q => q.Status).Must(v => string.IsNullOrEmpty(v) || Statuses.Contains(v, StringComparer.Ordinal))
            .WithMessage("The status filter is not supported.").OverridePropertyName("status");
        _ = RuleFor(q => q.Severity).Must(v => string.IsNullOrEmpty(v) || AlertSeverities.All.Contains(v, StringComparer.Ordinal))
            .WithMessage("The severity is not supported.").OverridePropertyName("severity");
        _ = RuleFor(q => q.TenantId).Must(v => string.IsNullOrEmpty(v) || Guid.TryParse(v, out _))
            .WithMessage("The company identifier is not valid.").OverridePropertyName("tenant_id");
    }
}
