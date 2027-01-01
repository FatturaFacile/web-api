// <copyright file="RequestSupplierLoginCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="RequestSupplierLoginCommand"/>.</summary>
public sealed class RequestSupplierLoginCommandValidator : AbstractValidator<RequestSupplierLoginCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RequestSupplierLoginCommandValidator"/> class.</summary>
    public RequestSupplierLoginCommandValidator()
    {
        _ = RuleFor(c => c.Email).NotEmpty().EmailAddress().MaximumLength(255);
    }
}
