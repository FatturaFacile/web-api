// <copyright file="RecordInspectionBatchCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FluentValidation;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Validates <see cref="RecordInspectionBatchCommand"/>.
/// </summary>
public sealed class RecordInspectionBatchCommandValidator : AbstractValidator<RecordInspectionBatchCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RecordInspectionBatchCommandValidator"/> class.
    /// </summary>
    /// <param name="clock">The clock.</param>
    public RecordInspectionBatchCommandValidator(IDateTimeProvider clock)
    {
        _ = RuleFor(x => x.HiveIds)
            .Must(ids => ids!.Count is >= 1 and <= 200)
            .When(x => x.HiveIds is not null)
            .OverridePropertyName("hive_ids")
            .WithMessage("The hive ids field must have between 1 and 200 items.");
        _ = RuleFor(x => x.Input).SetValidator(new InspectionInputValidator(clock)).OverridePropertyName(string.Empty);
    }
}
