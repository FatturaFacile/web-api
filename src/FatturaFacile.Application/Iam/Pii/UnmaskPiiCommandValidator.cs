// <copyright file="UnmaskPiiCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Pii;

/// <summary>
/// Validates <see cref="UnmaskPiiCommand"/>.
/// </summary>
public sealed class UnmaskPiiCommandValidator : AbstractValidator<UnmaskPiiCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UnmaskPiiCommandValidator"/> class.
    /// </summary>
    /// <param name="reader">The catalog of the unmaskable entity types.</param>
    public UnmaskPiiCommandValidator(IPiiFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        _ = RuleFor(r => r.EntityType)
            .NotEmpty()
            .Must(type => reader.EntityTypes.Contains(type, StringComparer.Ordinal))
            .WithMessage("The selected entity type is invalid.")
            .OverridePropertyName("entity_type");
        _ = RuleFor(r => r.EntityId).NotEmpty().MaximumLength(64).OverridePropertyName("entity_id");
        _ = RuleFor(r => r.Field).NotEmpty().MaximumLength(64).OverridePropertyName("field");
        _ = RuleFor(r => r.Justification).NotEmpty().MinimumLength(10).MaximumLength(500).OverridePropertyName("justification");
    }
}
