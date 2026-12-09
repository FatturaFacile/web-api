// <copyright file="SaveFiscalParameterCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Crm;
using FatturaFacile.Domain.AgentCommissions;
using FluentValidation;

namespace FatturaFacile.Application.AgentCommissions.FiscalParameters;

/// <summary>
/// Validates <see cref="SaveFiscalParameterCommand"/> (the rules of the Laravel "SaveFiscalOverrideRequest").
/// </summary>
public sealed class SaveFiscalParameterCommandValidator : OptionalFieldValidator<SaveFiscalParameterCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SaveFiscalParameterCommandValidator"/> class.
    /// </summary>
    public SaveFiscalParameterCommandValidator()
    {
        RequiredText(c => c.Code, "code", FiscalParameterCodes.MaxLength, _ => true);
        Choice(c => c.Code, "code", FiscalParameterCodes.All);
        Choice(c => c.MandateType, "mandate_type", EnasarcoMandates.All);
        _ = RuleFor(c => c.Year.Value)
            .Custom((year, context) =>
            {
                if (year is { } value && value < FiscalParameter.MinYear)
                {
                    context.AddFailure("year", $"The year field must be at least {FiscalParameter.MinYear.ToString(CultureInfo.InvariantCulture)}.");
                }
                else if (year is { } high && high > FiscalParameter.MaxYear)
                {
                    context.AddFailure("year", $"The year field must not be greater than {FiscalParameter.MaxYear.ToString(CultureInfo.InvariantCulture)}.");
                }
            });
    }
}
