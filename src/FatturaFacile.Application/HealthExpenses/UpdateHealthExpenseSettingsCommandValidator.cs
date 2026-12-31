// <copyright file="UpdateHealthExpenseSettingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HealthExpenses;
using FluentValidation;

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>Validates <see cref="UpdateHealthExpenseSettingsCommand"/>.</summary>
public sealed class UpdateHealthExpenseSettingsCommandValidator : AbstractValidator<UpdateHealthExpenseSettingsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateHealthExpenseSettingsCommandValidator"/> class.</summary>
    public UpdateHealthExpenseSettingsCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(UpdateHealthExpenseSettingsCommand command, ValidationContext<UpdateHealthExpenseSettingsCommand> context)
    {
        HealthExpenseChecks.Required(context, "is_enabled", command.IsEnabled is null);
        HealthExpenseChecks.OneOf(context, "subject_type", command.SubjectType, HealthExpenseSubjectTypes.All);
        HealthExpenseChecks.Matches(context, "owner_fiscal_code", command.OwnerFiscalCode, "^[A-Za-z0-9]{11,16}$");
        HealthExpenseChecks.MaxLength(context, "region_code", command.RegionCode, 3);
        HealthExpenseChecks.MaxLength(context, "asl_code", command.AslCode, 3);
        HealthExpenseChecks.MaxLength(context, "ssa_code", command.SsaCode, 6);
    }
}
