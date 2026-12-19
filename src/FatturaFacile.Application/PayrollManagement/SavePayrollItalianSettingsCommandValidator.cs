// <copyright file="SavePayrollItalianSettingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates <see cref="SavePayrollItalianSettingsCommand"/>.</summary>
public sealed class SavePayrollItalianSettingsCommandValidator : AbstractValidator<SavePayrollItalianSettingsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SavePayrollItalianSettingsCommandValidator"/> class.</summary>
    public SavePayrollItalianSettingsCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            PayrollSettingsRules.CheckText(command.InpsCompanyNumber, "inps_company_number", 30, context);
            PayrollSettingsRules.CheckText(command.InpsOfficeCode, "inps_office_code", 30, context);
            PayrollSettingsRules.CheckText(command.InailCode, "inail_code", 30, context);
            PayrollSettingsRules.CheckNumber(command.EmployeeInpsRatePercent, "employee_inps_rate_percent", 0m, 100m, exclusive: false, context);
            PayrollSettingsRules.CheckNumber(command.EmployerInpsRatePercent, "employer_inps_rate_percent", 0m, 100m, exclusive: false, context);
        });
    }
}
