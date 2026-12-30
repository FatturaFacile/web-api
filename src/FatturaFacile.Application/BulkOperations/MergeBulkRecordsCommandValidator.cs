// <copyright file="MergeBulkRecordsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Validates <see cref="MergeBulkRecordsCommand"/>.</summary>
public sealed class MergeBulkRecordsCommandValidator : AbstractValidator<MergeBulkRecordsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="MergeBulkRecordsCommandValidator"/> class.</summary>
    public MergeBulkRecordsCommandValidator()
    {
        _ = RuleFor(c => c.Input.Entity).Must(e => BulkEntityRegistry.Find(e) is not null)
            .WithMessage("The entity is not supported.").OverridePropertyName("entity");
        _ = RuleFor(c => c.Input.SurvivorId).Must(v => Guid.TryParse(v, out _))
            .WithMessage("The surviving record is required.").OverridePropertyName("survivor_id");
        _ = RuleFor(c => c.Input.DuplicateIds).Must(v => v is { Count: > 0 and <= 50 } && v.All(i => Guid.TryParse(i, out _)))
            .WithMessage("Between 1 and 50 duplicates are needed.").OverridePropertyName("duplicate_ids");
    }
}
