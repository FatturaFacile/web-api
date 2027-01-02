// <copyright file="LookupAsnQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// Validates <see cref="LookupAsnQuery"/>.
/// </summary>
public sealed class LookupAsnQueryValidator : AbstractValidator<LookupAsnQuery>
{
    /// <summary>Initializes a new instance of the <see cref="LookupAsnQueryValidator"/> class.</summary>
    public LookupAsnQueryValidator()
    {
        _ = RuleFor(q => q.Code).NotEmpty().MaximumLength(60);
    }
}
