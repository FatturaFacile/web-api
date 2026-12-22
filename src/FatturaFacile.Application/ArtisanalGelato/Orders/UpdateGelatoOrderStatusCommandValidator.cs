// <copyright file="UpdateGelatoOrderStatusCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArtisanalGelato;
using FluentValidation;

namespace FatturaFacile.Application.ArtisanalGelato.Orders;

/// <summary>
/// Validates <see cref="UpdateGelatoOrderStatusCommand"/>.
/// </summary>
public sealed class UpdateGelatoOrderStatusCommandValidator : AbstractValidator<UpdateGelatoOrderStatusCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateGelatoOrderStatusCommandValidator"/> class.
    /// </summary>
    public UpdateGelatoOrderStatusCommandValidator()
    {
        _ = RuleFor(x => x.Status.Value)
            .NotEmpty().WithMessage("The status field is required.")
            .Must(v => v is not null && GelatoOrderStatuses.TransitionTargets.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected status is invalid.");
    }
}
