// <copyright file="PublishSdsRevisionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Requires the confirmation of a publication.</summary>
public sealed class PublishSdsRevisionCommandValidator : AbstractValidator<PublishSdsRevisionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="PublishSdsRevisionCommandValidator"/> class.</summary>
    public PublishSdsRevisionCommandValidator()
    {
        _ = RuleFor(c => c.Confirm).Equal(toCompare: true).OverridePropertyName("confirm").WithMessage("The confirm field must be accepted.");
    }
}
