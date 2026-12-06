// <copyright file="ListPaymentRunsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;
using FluentValidation;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Validates the filters of the payment run list (Laravel "PaymentRunIndexRequest").
/// </summary>
public sealed class ListPaymentRunsQueryValidator : AbstractValidator<ListPaymentRunsQuery>
{
    private static readonly string[] Statuses = [PaymentRunStatuses.Draft, PaymentRunStatuses.PendingCfoApproval, PaymentRunStatuses.Authorized, PaymentRunStatuses.Rejected, PaymentRunStatuses.Executed, PaymentRunStatuses.Cancelled];

    /// <summary>
    /// Initializes a new instance of the <see cref="ListPaymentRunsQueryValidator"/> class.
    /// </summary>
    public ListPaymentRunsQueryValidator()
    {
        _ = RuleFor(q => q.Filter.Status)
            .Must(value => Statuses.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected status is invalid.")
            .When(q => !string.IsNullOrWhiteSpace(q.Filter.Status))
            .OverridePropertyName("status");
        _ = RuleFor(q => q.Filter.SupplierId)
            .Must(value => PayableInputs.Id(value) is not null)
            .WithMessage("The supplier id field must be a valid UUID.")
            .When(q => !string.IsNullOrWhiteSpace(q.Filter.SupplierId))
            .OverridePropertyName("supplier_id");
        _ = RuleFor(q => q.Filter.PerPage)
            .Must(value => PayableInputs.Number(value) is >= 1 and <= 100)
            .WithMessage("The per page field must be an integer between 1 and 100.")
            .When(q => !string.IsNullOrWhiteSpace(q.Filter.PerPage))
            .OverridePropertyName("per_page");
        _ = RuleFor(q => q.Filter.Page)
            .Must(value => PayableInputs.Number(value) is >= 1)
            .WithMessage("The page field must be an integer of at least 1.")
            .When(q => !string.IsNullOrWhiteSpace(q.Filter.Page))
            .OverridePropertyName("page");
    }
}
