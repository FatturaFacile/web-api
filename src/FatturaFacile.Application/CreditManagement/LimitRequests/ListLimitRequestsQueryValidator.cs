// <copyright file="ListLimitRequestsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CreditManagement;
using FluentValidation;

namespace FatturaFacile.Application.CreditManagement.LimitRequests;

/// <summary>Validates <see cref="ListLimitRequestsQuery"/>.</summary>
public sealed class ListLimitRequestsQueryValidator : AbstractValidator<ListLimitRequestsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListLimitRequestsQueryValidator"/> class.</summary>
    public ListLimitRequestsQueryValidator()
    {
        _ = RuleFor(q => q.CustomerId)
            .Must(value => string.IsNullOrEmpty(value) || Guid.TryParse(value, out _))
            .WithMessage("The customer id field must be a valid UUID.")
            .OverridePropertyName("customer_id");
        _ = RuleFor(q => q.Status)
            .Must(value => string.IsNullOrEmpty(value) || CreditLimitRequestStatuses.All.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected status is invalid.")
            .OverridePropertyName("status");
    }
}
