// <copyright file="ListSelfBillingSourcesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>The sources are read for a supplier or an agreement, in a period.</summary>
public sealed class ListSelfBillingSourcesQueryValidator : AbstractValidator<ListSelfBillingSourcesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListSelfBillingSourcesQueryValidator"/> class.</summary>
    public ListSelfBillingSourcesQueryValidator()
    {
        _ = RuleFor(q => q.AgreementId).NotNull().When(q => q.SupplierId is null);
        _ = RuleFor(q => q.From).NotNull();
        _ = RuleFor(q => q.To).NotNull().GreaterThanOrEqualTo(q => q.From).When(q => q.From is not null, ApplyConditionTo.CurrentValidator);
    }
}
