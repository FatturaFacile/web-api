// <copyright file="StoreSupplierDocumentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="StoreSupplierDocumentCommand"/>.</summary>
public sealed class StoreSupplierDocumentCommandValidator : AbstractValidator<StoreSupplierDocumentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="StoreSupplierDocumentCommandValidator"/> class.</summary>
    public StoreSupplierDocumentCommandValidator()
    {
        _ = RuleFor(c => c.SupplierId).NotEmpty();
        _ = RuleFor(c => c.Document.RequirementId).NotEmpty();
        _ = RuleFor(c => c.Document.Reference).MaximumLength(100);
        _ = RuleFor(c => c.Document.Notes).MaximumLength(2000);
    }
}
