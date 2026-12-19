// <copyright file="CreatePayrollPaymentBatchesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates <see cref="CreatePayrollPaymentBatchesCommand"/>.</summary>
public sealed class CreatePayrollPaymentBatchesCommandValidator : AbstractValidator<CreatePayrollPaymentBatchesCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreatePayrollPaymentBatchesCommandValidator"/> class.</summary>
    public CreatePayrollPaymentBatchesCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var allocations = command.Allocations;
            if (allocations is null || allocations.Count == 0)
            {
                context.AddFailure("allocations", "The allocations field is required.");
                return;
            }

            if (allocations.Count > CreatePayrollPaymentBatchesCommand.MaximumAllocations)
            {
                context.AddFailure("allocations", "The allocations field must not have more than 50 items.");
                return;
            }

            for (var index = 0; index < allocations.Count; index++)
            {
                var prefix = string.Create(CultureInfo.InvariantCulture, $"allocations.{index}");
                if (allocations[index].BankAccountId is null)
                {
                    context.AddFailure(prefix + ".bank_account_id", "The bank account id field is required.");
                }

                if (allocations[index].EmployeeIds?.Any(id => id is null) == true)
                {
                    context.AddFailure(prefix + ".employee_ids", "The employee ids field must contain valid UUIDs.");
                }
            }
        });
    }
}
