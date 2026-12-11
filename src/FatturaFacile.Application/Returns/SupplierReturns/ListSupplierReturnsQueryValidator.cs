// <copyright file="ListSupplierReturnsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Returns;
using FluentValidation;

namespace FatturaFacile.Application.Returns.SupplierReturns;

/// <summary>
/// Validates <see cref="ListSupplierReturnsQuery"/> (the inline rules of Laravel "SupplierReturnController::index").
/// </summary>
public sealed class ListSupplierReturnsQueryValidator : AbstractValidator<ListSupplierReturnsQuery>
{
    /// <summary>The longest search text.</summary>
    public const int SearchMaxLength = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListSupplierReturnsQueryValidator"/> class.
    /// </summary>
    public ListSupplierReturnsQueryValidator()
    {
        _ = RuleFor(q => q.Status)
            .Must(SupplierReturnStatuses.IsValid).When(q => !string.IsNullOrWhiteSpace(q.Status))
            .WithMessage("The selected status is invalid.");
        _ = RuleFor(q => q.SupplierId)
            .Must(value => Guid.TryParse(value, out _)).When(q => !string.IsNullOrWhiteSpace(q.SupplierId))
            .WithMessage("The supplier id field must be a valid UUID.");
        _ = RuleFor(q => q.Search)
            .MaximumLength(SearchMaxLength).WithMessage("The search field must not be greater than 100 characters.");
    }
}
