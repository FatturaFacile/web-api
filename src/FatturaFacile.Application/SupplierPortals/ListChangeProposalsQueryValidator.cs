// <copyright file="ListChangeProposalsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="ListChangeProposalsQuery"/>.</summary>
public sealed class ListChangeProposalsQueryValidator : AbstractValidator<ListChangeProposalsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListChangeProposalsQueryValidator"/> class.</summary>
    public ListChangeProposalsQueryValidator()
    {
        _ = RuleFor(c => c.Status).Must(v => v is null || OrderCollaborationRules.Statuses.Contains(v, StringComparer.Ordinal));
    }
}
