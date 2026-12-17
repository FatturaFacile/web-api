// <copyright file="RescheduleMrpBlockCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.MrpPlanning.Schedule;

/// <summary>Checks the new placement.</summary>
public sealed class RescheduleMrpBlockCommandValidator : AbstractValidator<RescheduleMrpBlockCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RescheduleMrpBlockCommandValidator"/> class.</summary>
    public RescheduleMrpBlockCommandValidator()
    {
        this.Check((request, failures) =>
        {
            if (request.StartDate is null && request.EndDate is null && request.WorkCenterId is null)
            {
                failures.Add(new ValidationFailure("start_date", "Give a new start date, end date or work centre."));
            }

            if (request.StartDate is { } start && request.EndDate is { } end && end < start)
            {
                failures.Add(new ValidationFailure("end_date", "The end date must not precede the start date."));
            }
        });
    }
}
