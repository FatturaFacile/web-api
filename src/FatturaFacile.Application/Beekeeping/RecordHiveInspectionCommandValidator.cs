// <copyright file="RecordHiveInspectionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FluentValidation;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Validates <see cref="RecordHiveInspectionCommand"/>.
/// </summary>
public sealed class RecordHiveInspectionCommandValidator : AbstractValidator<RecordHiveInspectionCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RecordHiveInspectionCommandValidator"/> class.
    /// </summary>
    /// <param name="clock">The clock.</param>
    public RecordHiveInspectionCommandValidator(IDateTimeProvider clock)
    {
        _ = RuleFor(x => x.Input).SetValidator(new InspectionInputValidator(clock)).OverridePropertyName(string.Empty);
    }
}
