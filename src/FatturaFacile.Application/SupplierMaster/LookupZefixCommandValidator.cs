// <copyright file="LookupZefixCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The rules of a Zefix lookup.</summary>
public sealed class LookupZefixCommandValidator : AbstractValidator<LookupZefixCommand>
{
    /// <summary>Initializes a new instance of the <see cref="LookupZefixCommandValidator"/> class.</summary>
    public LookupZefixCommandValidator()
    {
        _ = RuleFor(c => c.Uid).NotEmpty().When(c => string.IsNullOrEmpty(c.Name)).OverridePropertyName("uid");
        _ = RuleFor(c => c.Uid).MaximumLength(30).OverridePropertyName("uid");
        _ = RuleFor(c => c.Name).Length(3, 150).When(c => !string.IsNullOrEmpty(c.Name)).OverridePropertyName("name");
    }
}
