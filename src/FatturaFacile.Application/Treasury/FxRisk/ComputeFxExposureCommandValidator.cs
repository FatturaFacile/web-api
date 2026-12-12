// <copyright file="ComputeFxExposureCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Treasury.Common;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.FxRisk;

/// <summary>Validates <see cref="ComputeFxExposureCommand"/>.</summary>
public sealed class ComputeFxExposureCommandValidator : AbstractValidator<ComputeFxExposureCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ComputeFxExposureCommandValidator"/> class.</summary>
    public ComputeFxExposureCommandValidator()
    {
        this.Check((command, failures) =>
        {
            if (command.AsOfDate is not null && !IsoDate.TryParse(command.AsOfDate, out _))
            {
                ContractRules.Add(failures, "as_of_date", "The as of date field must be a valid date.");
            }

            if (command.CompanyId is not null && !Guid.TryParse(command.CompanyId, out _))
            {
                ContractRules.Add(failures, "company_id", "The company id field must be a valid UUID.");
            }
        });
    }
}
