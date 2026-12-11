// <copyright file="ListWarrantyClaimsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Returns;
using FluentValidation;

namespace FatturaFacile.Application.Returns.Claims;

/// <summary>
/// Validates <see cref="ListWarrantyClaimsQuery"/> (the inline rules of Laravel "WarrantyClaimController::index").
/// </summary>
public sealed class ListWarrantyClaimsQueryValidator : AbstractValidator<ListWarrantyClaimsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListWarrantyClaimsQueryValidator"/> class.
    /// </summary>
    public ListWarrantyClaimsQueryValidator()
    {
        _ = RuleFor(q => q.Status)
            .Must(WarrantyClaimStatuses.IsValid).When(q => !string.IsNullOrWhiteSpace(q.Status))
            .WithMessage("The selected status is invalid.");
        _ = RuleFor(q => q.WarrantyId)
            .Must(value => Guid.TryParse(value, out _)).When(q => !string.IsNullOrWhiteSpace(q.WarrantyId))
            .WithMessage("The warranty id field must be a valid UUID.");
        _ = RuleFor(q => q.RmaId)
            .Must(value => Guid.TryParse(value, out _)).When(q => !string.IsNullOrWhiteSpace(q.RmaId))
            .WithMessage("The rma id field must be a valid UUID.");
    }
}
