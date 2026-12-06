// <copyright file="GrIrPeriodValidator{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// The validation of the "period" field shared by the preview and the run of a GR/IR closing (Laravel
/// "GrIrClosingPeriodRequest"): required, written as "yyyy-MM".
/// </summary>
/// <typeparam name="T">The validated request.</typeparam>
public abstract class GrIrPeriodValidator<T> : AbstractValidator<T>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GrIrPeriodValidator{T}"/> class.
    /// </summary>
    /// <param name="period">The period of the request.</param>
    protected GrIrPeriodValidator(Expression<Func<T, string?>> period)
    {
        ArgumentNullException.ThrowIfNull(period);
        var read = period.Compile();
        _ = RuleFor(period)
            .NotEmpty()
            .WithMessage("The period field is required.")
            .OverridePropertyName("period");
        _ = RuleFor(period)
            .Must(value => GrIrPeriod.TryEnd(value, out _))
            .WithMessage("The period field must match the format Y-m.")
            .When(request => !string.IsNullOrEmpty(read(request)))
            .OverridePropertyName("period");
    }
}
