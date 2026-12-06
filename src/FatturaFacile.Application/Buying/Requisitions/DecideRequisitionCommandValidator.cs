// <copyright file="DecideRequisitionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying;
using FluentValidation;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Validates <see cref="DecideRequisitionCommand"/>: a rejection on the v1 routes needs a comment of at least 3 characters.
/// </summary>
public sealed class DecideRequisitionCommandValidator : AbstractValidator<DecideRequisitionCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DecideRequisitionCommandValidator"/> class.
    /// </summary>
    public DecideRequisitionCommandValidator()
    {
        _ = RuleFor(c => c.Comment)
            .Must(comment => comment is { Length: >= 3 })
            .WithMessage("A comment of at least 3 characters is required to reject a requisition.")
            .When(c => !c.Approve && !c.Legacy)
            .OverridePropertyName("comment");
        _ = RuleFor(c => c.Comment)
            .MaximumLength(2000)
            .WithMessage("The comment field must not be greater than 2000 characters.")
            .OverridePropertyName("comment");
        _ = RuleFor(c => c.Channel)
            .Must(channel => StatusMatch.In(channel, "web", "mobile"))
            .WithMessage("The channel must be web or mobile.")
            .When(c => c.Channel is not null)
            .OverridePropertyName("channel");
    }
}
