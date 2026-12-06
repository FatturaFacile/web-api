// <copyright file="ListDsarRequestsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;
using FluentValidation;

namespace FatturaFacile.Application.Privacy.Governance.Dsar;

/// <summary>
/// Validates <see cref="ListDsarRequestsQuery"/> with the inline rules of Laravel "DsarController::index".
/// </summary>
public sealed class ListDsarRequestsQueryValidator : AbstractValidator<ListDsarRequestsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListDsarRequestsQueryValidator"/> class.
    /// </summary>
    public ListDsarRequestsQueryValidator()
    {
        _ = RuleFor(q => q.Status)
            .Must(DsarStatuses.IsValid)
            .WithMessage("The selected status is invalid.")
            .OverridePropertyName("status")
            .When(q => !string.IsNullOrWhiteSpace(q.Status));
    }
}
