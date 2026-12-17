// <copyright file="UpdateMpsBucketCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MasterSchedule;
using FluentValidation;

namespace FatturaFacile.Application.MasterSchedule.Buckets;

/// <summary>Validates <see cref="UpdateMpsBucketCommand"/>.</summary>
public sealed class UpdateMpsBucketCommandValidator : AbstractValidator<UpdateMpsBucketCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateMpsBucketCommandValidator"/> class.</summary>
    public UpdateMpsBucketCommandValidator()
    {
        _ = RuleFor(c => c.Field).Must(f => MpsVocabulary.Fields.Contains(f, StringComparer.Ordinal)).OverridePropertyName("field").WithMessage("The selected field is invalid.");
        _ = RuleFor(c => c.Value).InclusiveBetween(0m, 999_999_999_999m).OverridePropertyName("value");
        _ = RuleFor(c => c.Note).MaximumLength(1000).OverridePropertyName("note");
    }
}
