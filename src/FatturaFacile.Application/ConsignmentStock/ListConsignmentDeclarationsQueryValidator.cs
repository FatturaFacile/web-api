// <copyright file="ListConsignmentDeclarationsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ConsignmentStock;
using FluentValidation;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Validates <see cref="ListConsignmentDeclarationsQuery"/>.
/// </summary>
public sealed class ListConsignmentDeclarationsQueryValidator : AbstractValidator<ListConsignmentDeclarationsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListConsignmentDeclarationsQueryValidator"/> class.
    /// </summary>
    public ListConsignmentDeclarationsQueryValidator()
    {
        _ = RuleFor(q => q.DeclarationType).Must(v => string.IsNullOrEmpty(v) || ConsignmentVocabulary.DeclarationTypes.Contains(v, StringComparer.Ordinal)).OverridePropertyName("declaration_type").WithMessage("The selected declaration type is invalid.");
    }
}
