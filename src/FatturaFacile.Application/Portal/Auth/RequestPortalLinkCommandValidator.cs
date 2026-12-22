// <copyright file="RequestPortalLinkCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Portal.Auth;

/// <summary>
/// Validates <see cref="RequestPortalLinkCommand"/>.
/// </summary>
public sealed class RequestPortalLinkCommandValidator : AbstractValidator<RequestPortalLinkCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RequestPortalLinkCommandValidator"/> class.</summary>
    public RequestPortalLinkCommandValidator()
    {
        _ = RuleFor(x => x.Email)
            .NotEmpty()
            .MaximumLength(254)
            .EmailAddress();
    }
}
