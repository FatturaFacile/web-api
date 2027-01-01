// <copyright file="SaveEtimMappingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Rules of <see cref="SaveEtimMappingCommand"/>.</summary>
public sealed class SaveEtimMappingCommandValidator : AbstractValidator<SaveEtimMappingCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SaveEtimMappingCommandValidator"/> class.
    /// </summary>
    public SaveEtimMappingCommandValidator()
    {
        _ = RuleFor(c => c.Input.EtimClassCode).NotEmpty().When(c => c.Id is null).OverridePropertyName("etim_class_code");
        _ = RuleFor(c => c.Input.EtimClassCode).MaximumLength(20).OverridePropertyName("etim_class_code");
        _ = RuleFor(c => c.Input.EtimVersion).MaximumLength(10).OverridePropertyName("etim_version");
        _ = RuleFor(c => c.Input.ProductCategoryId).NotNull().When(c => c.Id is null).OverridePropertyName("product_category_id");
    }
}
