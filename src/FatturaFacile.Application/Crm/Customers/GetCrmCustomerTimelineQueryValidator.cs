// <copyright file="GetCrmCustomerTimelineQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Crm.Customers;

/// <summary>Validates <see cref="GetCrmCustomerTimelineQuery"/>.</summary>
public sealed class GetCrmCustomerTimelineQueryValidator : AbstractValidator<GetCrmCustomerTimelineQuery>
{
    private static readonly string[] Kinds = ["activity", "opportunity", "invoice", "ticket", "work_order", "contract", "lead"];

    /// <summary>Initializes a new instance of the <see cref="GetCrmCustomerTimelineQueryValidator"/> class.</summary>
    public GetCrmCustomerTimelineQueryValidator()
    {
        _ = RuleForEach(q => q.Types).Must(v => Kinds.Contains(v, StringComparer.Ordinal)).OverridePropertyName("types").WithMessage("The type is not valid.");
        _ = RuleFor(q => q.Limit).InclusiveBetween(1, 200).OverridePropertyName("limit");
        _ = RuleFor(q => q.To).Must((q, to) => !(to < q.From)).OverridePropertyName("to").WithMessage("The end cannot precede the start.");
    }
}
