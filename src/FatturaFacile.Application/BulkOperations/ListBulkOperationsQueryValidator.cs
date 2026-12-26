// <copyright file="ListBulkOperationsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BulkOperations;
using FluentValidation;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Validates <see cref="ListBulkOperationsQuery"/>.</summary>
public sealed class ListBulkOperationsQueryValidator : AbstractValidator<ListBulkOperationsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListBulkOperationsQueryValidator"/> class.</summary>
    public ListBulkOperationsQueryValidator()
    {
        _ = RuleFor(q => q.Type).Must(v => v is null || BulkOperationTypes.All.Contains(v, StringComparer.Ordinal))
            .WithMessage("The type is not supported.").OverridePropertyName("type");
        _ = RuleFor(q => q.Status).Must(v => v is null || BulkOperationStatuses.All.Contains(v, StringComparer.Ordinal))
            .WithMessage("The status is not supported.").OverridePropertyName("status");
        _ = RuleFor(q => q.EntityType).MaximumLength(60).OverridePropertyName("entity_type");
    }
}
