// <copyright file="ImportAccountingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Checks <see cref="ImportAccountingCommand"/>.</summary>
public sealed class ImportAccountingCommandValidator : AbstractValidator<ImportAccountingCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ImportAccountingCommandValidator"/> class.</summary>
    public ImportAccountingCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            ItalianPayrollRules.Amount(context, command.TotalGrossWages, "total_gross_wages", required: true);
            ItalianPayrollRules.Amount(context, command.InpsEmployeeWithholding, "inps_employee_withholding", required: true);
            ItalianPayrollRules.Amount(context, command.InpsEmployerContribution, "inps_employer_contribution", required: true);
            ItalianPayrollRules.Amount(context, command.IrpefWithholding, "irpef_withholding", required: true);
            ItalianPayrollRules.Amount(context, command.RegionalMunicipalAddizionali, "regional_municipal_addizionali", required: true);
            ItalianPayrollRules.Amount(context, command.TfrMonthlyAccrual, "tfr_monthly_accrual", required: true);
            ItalianPayrollRules.Amount(context, command.TfrFondoTesoreriaOrPrevidenza, "tfr_fondo_tesoreria_or_previdenza", required: true);
            ItalianPayrollRules.Amount(context, command.InailAccrual, "inail_accrual", required: false);
            ItalianPayrollRules.Amount(context, command.NetPayable, "net_payable", required: true);
            if (command.EmployeeNets is null)
            {
                return;
            }

            for (var index = 0; index < command.EmployeeNets.Count; index++)
            {
                var item = command.EmployeeNets[index];
                if (item.EmployeeId is null)
                {
                    var key = ItalianPayrollRules.ItemKey("employee_nets", index, "employee_id");
                    context.AddFailure(key, $"The {ItalianPayrollRules.Label(key)} field is required.");
                }

                ItalianPayrollRules.Amount(context, item.NetAmount, ItalianPayrollRules.ItemKey("employee_nets", index, "net_amount"), required: true);
            }
        });
    }
}
