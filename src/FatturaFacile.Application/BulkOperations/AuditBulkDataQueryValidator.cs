// <copyright file="AuditBulkDataQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Validates <see cref="AuditBulkDataQuery"/>.</summary>
public sealed class AuditBulkDataQueryValidator : AbstractValidator<AuditBulkDataQuery>
{
    /// <summary>Initializes a new instance of the <see cref="AuditBulkDataQueryValidator"/> class.</summary>
    public AuditBulkDataQueryValidator()
    {
        _ = RuleFor(q => q.Entity).Must(e => BulkEntityRegistry.Find(e) is not null)
            .WithMessage("The entity is not supported.").OverridePropertyName("entity");
    }
}
