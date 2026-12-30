// <copyright file="BulkUpdateInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Validates the shape of a bulk update.</summary>
public sealed class BulkUpdateInputValidator : AbstractValidator<BulkUpdateInput>
{
    /// <summary>The largest number of explicit records.</summary>
    public const int MaxIds = 10000;

    /// <summary>The largest number of changes.</summary>
    public const int MaxChanges = 20;

    /// <summary>Initializes a new instance of the <see cref="BulkUpdateInputValidator"/> class.</summary>
    public BulkUpdateInputValidator()
    {
        _ = RuleFor(i => i.Entity).Must(e => BulkEntityRegistry.Find(e) is not null)
            .WithMessage("The entity is not supported.").OverridePropertyName("entity");
        _ = RuleFor(i => i.Ids).Must(v => v is null || v.Count <= MaxIds).WithMessage("Too many records are selected.").OverridePropertyName("ids");
        _ = RuleFor(i => i.Search).MaximumLength(200).OverridePropertyName("search");
        _ = RuleFor(i => i.Changes).Must(v => v is { Count: > 0 and <= MaxChanges }).WithMessage("Between 1 and 20 changes are needed.").OverridePropertyName("changes");
    }
}
