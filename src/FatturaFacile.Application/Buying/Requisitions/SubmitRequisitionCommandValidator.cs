// <copyright file="SubmitRequisitionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying;
using FluentValidation;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Validates <see cref="SubmitRequisitionCommand"/>: the channel is "web" or "mobile".
/// </summary>
public sealed class SubmitRequisitionCommandValidator : AbstractValidator<SubmitRequisitionCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SubmitRequisitionCommandValidator"/> class.
    /// </summary>
    public SubmitRequisitionCommandValidator()
    {
        _ = RuleFor(c => c.Channel)
            .Must(channel => StatusMatch.In(channel, "web", "mobile"))
            .WithMessage("The channel must be web or mobile.")
            .When(c => c.Channel is not null)
            .OverridePropertyName("channel");
    }
}
