// <copyright file="ListBulkDuplicateGroupsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Validates <see cref="ListBulkDuplicateGroupsQuery"/>.</summary>
public sealed class ListBulkDuplicateGroupsQueryValidator : AbstractValidator<ListBulkDuplicateGroupsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListBulkDuplicateGroupsQueryValidator"/> class.</summary>
    public ListBulkDuplicateGroupsQueryValidator()
    {
        _ = RuleFor(q => q.Entity).Must(e => BulkEntityRegistry.Find(e) is not null)
            .WithMessage("The entity is not supported.").OverridePropertyName("entity");
        _ = RuleFor(q => q.Page).GreaterThanOrEqualTo(1).OverridePropertyName("page");
        _ = RuleFor(q => q.PerPage).InclusiveBetween(1, 100).OverridePropertyName("per_page");
    }
}
