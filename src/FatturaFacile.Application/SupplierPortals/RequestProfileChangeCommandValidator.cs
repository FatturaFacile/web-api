// <copyright file="RequestProfileChangeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="RequestProfileChangeCommand"/>.</summary>
public sealed class RequestProfileChangeCommandValidator : AbstractValidator<RequestProfileChangeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RequestProfileChangeCommandValidator"/> class.</summary>
    public RequestProfileChangeCommandValidator()
    {
        _ = RuleFor(c => c.Input.CompanyName).MaximumLength(190);
        _ = RuleFor(c => c.Input.Email).EmailAddress().MaximumLength(190);
        _ = RuleFor(c => c.Input.Phone).MaximumLength(40);
        _ = RuleFor(c => c.Input.Pec).EmailAddress().MaximumLength(190);
        _ = RuleFor(c => c.Input.SdiCode).MaximumLength(7);
        _ = RuleFor(c => c.Input.Reason).MaximumLength(2000);
    }
}
