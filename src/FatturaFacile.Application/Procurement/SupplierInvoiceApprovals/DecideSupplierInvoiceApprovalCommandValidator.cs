// <copyright file="DecideSupplierInvoiceApprovalCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Procurement.SupplierInvoiceApprovals;

/// <summary>
/// Validates <see cref="DecideSupplierInvoiceApprovalCommand"/>.
/// </summary>
public sealed class DecideSupplierInvoiceApprovalCommandValidator : AbstractValidator<DecideSupplierInvoiceApprovalCommand>
{
    /// <summary>
    /// The maximum length of the comment.
    /// </summary>
    public const int CommentMaxLength = 2000;

    /// <summary>
    /// Initializes a new instance of the <see cref="DecideSupplierInvoiceApprovalCommandValidator"/> class.
    /// </summary>
    public DecideSupplierInvoiceApprovalCommandValidator()
    {
        _ = RuleFor(c => c.Comment)
            .MaximumLength(CommentMaxLength)
            .WithMessage("The comment field must not be greater than 2000 characters.")
            .OverridePropertyName("comment");
    }
}
