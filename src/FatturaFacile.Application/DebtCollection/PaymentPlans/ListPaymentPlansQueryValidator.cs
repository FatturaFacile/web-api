// <copyright file="ListPaymentPlansQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.DebtCollection.Common;
using FluentValidation;

namespace FatturaFacile.Application.DebtCollection.PaymentPlans;

/// <summary>Validates <see cref="ListPaymentPlansQuery"/>.</summary>
public sealed class ListPaymentPlansQueryValidator : AbstractValidator<ListPaymentPlansQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListPaymentPlansQueryValidator"/> class.</summary>
    public ListPaymentPlansQueryValidator()
    {
        this.Check((query, failures) => DebtFilterRules.Uuid(failures, "customer_id", query.CustomerId));
    }
}
