// <copyright file="ListExpiringSupplierDocumentsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Validates <see cref="ListExpiringSupplierDocumentsQuery"/>: "days" is an integer from 0 to 365.
/// </summary>
public sealed class ListExpiringSupplierDocumentsQueryValidator : AbstractValidator<ListExpiringSupplierDocumentsQuery>
{
    /// <summary>
    /// The longest horizon.
    /// </summary>
    public const int MaxDays = 365;

    /// <summary>
    /// The horizon used when the caller sends none.
    /// </summary>
    public const int DefaultDays = 30;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListExpiringSupplierDocumentsQueryValidator"/> class.
    /// </summary>
    public ListExpiringSupplierDocumentsQueryValidator()
    {
        _ = RuleFor(q => q.Days)
            .Must(text => ProcurementInputs.WholeNumber(text) is not null)
            .WithMessage("The days field must be an integer.")
            .When(q => !string.IsNullOrWhiteSpace(q.Days))
            .OverridePropertyName("days");
        _ = RuleFor(q => q.Days)
            .Must(text => ProcurementInputs.WholeNumber(text) >= 0)
            .WithMessage("The days field must be at least 0.")
            .When(q => ProcurementInputs.WholeNumber(q.Days) is not null)
            .OverridePropertyName("days");
        _ = RuleFor(q => q.Days)
            .Must(text => ProcurementInputs.WholeNumber(text) <= MaxDays)
            .WithMessage("The days field must not be greater than 365.")
            .When(q => ProcurementInputs.WholeNumber(q.Days) is not null)
            .OverridePropertyName("days");
    }
}
