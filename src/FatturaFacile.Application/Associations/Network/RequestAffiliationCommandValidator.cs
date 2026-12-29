// <copyright file="RequestAffiliationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Network;

/// <summary>Validates <see cref="RequestAffiliationCommand"/>.</summary>
public sealed class RequestAffiliationCommandValidator : AbstractValidator<RequestAffiliationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RequestAffiliationCommandValidator"/> class.</summary>
    public RequestAffiliationCommandValidator()
    {
        _ = RuleFor(x => x.AffiliationCode).NotEmpty().Length(32).OverridePropertyName("affiliation_code");
    }
}
