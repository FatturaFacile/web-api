// <copyright file="MoveCmmsAssetCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Cmms.Assets;

/// <summary>Validates <see cref="MoveCmmsAssetCommand"/>.</summary>
public sealed class MoveCmmsAssetCommandValidator : AbstractValidator<MoveCmmsAssetCommand>
{
    /// <summary>Initializes a new instance of the <see cref="MoveCmmsAssetCommandValidator"/> class.</summary>
    public MoveCmmsAssetCommandValidator()
    {
        _ = RuleFor(x => x.ParentId).Must(x => x.HasValue).OverridePropertyName("parent_id").WithMessage("The parent id field must be present.");
    }
}
