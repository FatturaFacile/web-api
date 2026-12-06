// <copyright file="ListInvoiceMatchRunsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Validates the filters of the matching run list (Laravel "InvoiceMatchRunIndexRequest").
/// </summary>
public sealed class ListInvoiceMatchRunsQueryValidator : AbstractValidator<ListInvoiceMatchRunsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListInvoiceMatchRunsQueryValidator"/> class.
    /// </summary>
    public ListInvoiceMatchRunsQueryValidator()
    {
        _ = RuleFor(q => q.Status)
            .Must(value => InvoiceMatchStatuses.All.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected status is invalid.")
            .When(q => !string.IsNullOrEmpty(q.Status))
            .OverridePropertyName("status");
        _ = RuleFor(q => q.MatchType)
            .Must(value => InvoiceMatchTypes.All.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected match type is invalid.")
            .When(q => !string.IsNullOrEmpty(q.MatchType))
            .OverridePropertyName("match_type");
        _ = RuleFor(q => q.SupplierId)
            .Must(value => Guid.TryParse(value, out _))
            .WithMessage("The supplier id field must be a valid UUID.")
            .When(q => !string.IsNullOrEmpty(q.SupplierId))
            .OverridePropertyName("supplier_id");
        _ = RuleFor(q => q.Search)
            .MaximumLength(100)
            .WithMessage("The search field must not be greater than 100 characters.")
            .OverridePropertyName("search");
        _ = RuleFor(q => q.Queue)
            .Must(value => string.Equals(value, ListInvoiceMatchRunsQueryHandler.BlockedQueue, StringComparison.Ordinal))
            .WithMessage("The selected queue is invalid.")
            .When(q => !string.IsNullOrEmpty(q.Queue))
            .OverridePropertyName("queue");
    }
}
