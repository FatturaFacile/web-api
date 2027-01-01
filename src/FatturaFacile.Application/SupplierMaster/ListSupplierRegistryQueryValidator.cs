// <copyright file="ListSupplierRegistryQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The rules of the registry listing.</summary>
public sealed class ListSupplierRegistryQueryValidator : AbstractValidator<ListSupplierRegistryQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListSupplierRegistryQueryValidator"/> class.</summary>
    public ListSupplierRegistryQueryValidator()
    {
        _ = RuleFor(q => q.Filter).SetValidator(new RegistryFilterValidator());
        _ = RuleFor(q => q.PerPage).InclusiveBetween(1, 100).OverridePropertyName("per_page");
        _ = RuleFor(q => q.Page).GreaterThanOrEqualTo(1).OverridePropertyName("page");
    }
}
