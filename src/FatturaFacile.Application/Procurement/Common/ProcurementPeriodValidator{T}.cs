// <copyright file="ProcurementPeriodValidator{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Procurement.Common;

/// <summary>
/// Validates a <see cref="ProcurementPeriodInput"/> inside any request (Laravel "ProcurementPeriodRequest").
/// </summary>
/// <typeparam name="T">The request.</typeparam>
public abstract class ProcurementPeriodValidator<T> : AbstractValidator<T>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ProcurementPeriodValidator{T}"/> class.
    /// </summary>
    /// <param name="read">Reads the period from the request.</param>
    protected ProcurementPeriodValidator(Func<T, ProcurementPeriodInput> read)
    {
        ArgumentNullException.ThrowIfNull(read);
        _ = RuleFor(r => read(r).From.Value)
            .Must(value => ProcurementInputs.StrictDay(value) is not null)
            .WithMessage("The from field must match the format Y-m-d.")
            .When(r => !string.IsNullOrWhiteSpace(read(r).From.Value))
            .OverridePropertyName("from");
        _ = RuleFor(r => read(r).To.Value)
            .Must(value => ProcurementInputs.StrictDay(value) is not null)
            .WithMessage("The to field must match the format Y-m-d.")
            .When(r => !string.IsNullOrWhiteSpace(read(r).To.Value))
            .OverridePropertyName("to");
        _ = RuleFor(r => read(r).To.Value)
            .Must((request, value) => ProcurementInputs.StrictDay(value)!.Value >= ProcurementInputs.StrictDay(read(request).From.Value)!.Value)
            .WithMessage("The to field must be a date after or equal to from.")
            .When(r => ProcurementInputs.StrictDay(read(r).To.Value) is not null && ProcurementInputs.StrictDay(read(r).From.Value) is not null)
            .OverridePropertyName("to");
        _ = RuleFor(r => read(r).Comments.Value)
            .MaximumLength(ProcurementLimits.CommentsMaxLength)
            .WithMessage("The comments field must not be greater than 2000 characters.")
            .OverridePropertyName("comments");
        _ = RuleFor(r => read(r).Dimension.Value)
            .Must(value => ProcurementPeriodInput.Dimensions.Contains(value!, StringComparer.Ordinal))
            .WithMessage("The selected dimension is invalid.")
            .When(r => !string.IsNullOrWhiteSpace(read(r).Dimension.Value))
            .OverridePropertyName("dimension");
    }
}
