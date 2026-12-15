// <copyright file="RemittanceInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CollectionRemittances.Common;
using FluentValidation;

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>The rules of the remittance forms.</summary>
public sealed class RemittanceInputValidator : AbstractValidator<RemittanceInput>
{
    private const int MaxItems = 500;

    /// <summary>Initializes a new instance of the <see cref="RemittanceInputValidator"/> class.</summary>
    public RemittanceInputValidator()
    {
        _ = RuleFor(i => i.BankAccountId).NotNull().OverridePropertyName("company_bank_account_id");
        _ = RuleFor(i => i.BatchType).NotEmpty()
            .Must(t => t is null || Domain.CollectionRemittances.CollectionBatchTypes.All.Contains(t, StringComparer.Ordinal))
            .WithMessage("The selected batch type is invalid.").OverridePropertyName("batch_type");
        _ = RuleFor(i => i.AccountingMode)
            .Must(m => m is null || Domain.CollectionRemittances.AccountingModes.All.Contains(m, StringComparer.Ordinal))
            .WithMessage("The selected accounting mode is invalid.").OverridePropertyName("accounting_mode");
        _ = RuleFor(i => i.InstallmentIds)
            .Must(ids => ids.Count is > 0 and <= MaxItems && !ids.Contains(Guid.Empty) && new HashSet<Guid>(ids).Count == ids.Count)
            .WithMessage("The installment ids field needs 1 to 500 distinct identifiers.").OverridePropertyName("installment_ids");
        _ = RuleFor(i => i.RemittanceDate).NotNull().OverridePropertyName("remittance_date");
        _ = RuleFor(i => i.ExecutionDate).NotNull()
            .Must((input, day) => day is null || input.RemittanceDate is null || day >= input.RemittanceDate)
            .WithMessage("The execution date field must be a date after or equal to remittance date.").OverridePropertyName("execution_date");
        _ = RuleFor(i => i.AdvancePercentage).InclusiveBetween(1m, 100m).OverridePropertyName("advance_percentage");
        _ = RuleFor(i => i.GraceDays).InclusiveBetween(0, 60).OverridePropertyName("grace_days");
        _ = RuleFor(i => i.Pain008Version).Must(v => v?.IsAnyOf("001.02", "001.08") != false)
            .WithMessage("The selected pain008 version is invalid.").OverridePropertyName("pain008_version");
        _ = RuleFor(i => i.SiaCode).Matches("^[A-Z0-9]{5}$").OverridePropertyName("sia_code");
        _ = RuleFor(i => i.FactorName).MaximumLength(140).OverridePropertyName("factor_name");
        _ = RuleFor(i => i.FactorIban).MaximumLength(34).OverridePropertyName("factor_iban");
    }
}
