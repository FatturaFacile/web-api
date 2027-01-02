// <copyright file="ListOwnChangeProposalsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="ListOwnChangeProposalsQuery"/>.</summary>
public sealed class ListOwnChangeProposalsQueryValidator : AbstractValidator<ListOwnChangeProposalsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListOwnChangeProposalsQueryValidator"/> class.</summary>
    public ListOwnChangeProposalsQueryValidator()
    {
        _ = RuleFor(c => c.Status).Must(v => v is null || OrderCollaborationRules.Statuses.Contains(v, StringComparer.Ordinal));
    }
}
