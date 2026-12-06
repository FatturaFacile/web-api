// <copyright file="SaveLedgerAccountMappingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Linq.Expressions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Mappings;

/// <summary>
/// Validates <see cref="SaveLedgerAccountMappingCommand"/> with the rules of Laravel "StoreAccountMappingRequest".
/// </summary>
public sealed class SaveLedgerAccountMappingCommandValidator : AbstractValidator<SaveLedgerAccountMappingCommand>
{
    /// <summary>
    /// The lowest allocation of a mapping.
    /// </summary>
    public const decimal MinAllocation = 0.01m;

    /// <summary>
    /// Initializes a new instance of the <see cref="SaveLedgerAccountMappingCommandValidator"/> class.
    /// </summary>
    /// <param name="accounts">The account repository.</param>
    public SaveLedgerAccountMappingCommandValidator(IRepository<LedgerAccount> accounts)
    {
        _ = RuleFor(c => c.SourceAccountId)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The source account id field is required.")
            .MustAsync((id, cancellationToken) => accounts.AnyAsync(a => a.Id == id, cancellationToken))
            .WithMessage("The selected source account id is invalid.")
            .OverridePropertyName("source_account_id");
        _ = When(c => c.TargetAccountId is not null, () =>
            RuleFor(c => c.TargetAccountId)
                .MustAsync((id, cancellationToken) => accounts.AnyAsync(a => a.Id == id, cancellationToken))
                .WithMessage("The selected target account id is invalid.")
                .OverridePropertyName("target_account_id"));

        Required(c => c.TargetStandard, "target_standard", LedgerAccountMapping.CodeMaxLength);
        Required(c => c.TargetAccountCode, "target_account_code", LedgerAccountMapping.CodeMaxLength);
        Required(c => c.TargetAccountName, "target_account_name", LedgerAccountMapping.NameMaxLength);
        _ = When(c => c.SourceStandard is not null, () =>
            RuleFor(c => c.SourceStandard)
                .MaximumLength(LedgerAccountMapping.CodeMaxLength)
                .WithMessage($"The source standard field must not be greater than {LedgerAccountMapping.CodeMaxLength.ToString(CultureInfo.InvariantCulture)} characters.")
                .OverridePropertyName("source_standard"));
        _ = When(c => c.Notes is not null, () =>
            RuleFor(c => c.Notes)
                .MaximumLength(LedgerAccountMapping.NotesMaxLength)
                .WithMessage($"The notes field must not be greater than {LedgerAccountMapping.NotesMaxLength.ToString(CultureInfo.InvariantCulture)} characters.")
                .OverridePropertyName("notes"));
        _ = When(c => c.MappingType is not null, () =>
            RuleFor(c => c.MappingType)
                .Must(MappingTypes.IsValid)
                .WithMessage("The selected mapping type is invalid.")
                .OverridePropertyName("mapping_type"));
        _ = When(c => c.AllocationPercentage is not null, () =>
            RuleFor(c => c.AllocationPercentage)
                .Cascade(CascadeMode.Stop)
                .GreaterThanOrEqualTo(MinAllocation)
                .WithMessage("The allocation percentage field must be at least 0.01.")
                .LessThanOrEqualTo(LedgerAccountMapping.FullAllocation)
                .WithMessage("The allocation percentage field must not be greater than 100.")
                .OverridePropertyName("allocation_percentage"));
    }

    private void Required(Expression<Func<SaveLedgerAccountMappingCommand, string?>> accessor, string name, int max)
    {
        var label = name.Replace('_', ' ');
        _ = RuleFor(accessor)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage($"The {label} field is required.")
            .MaximumLength(max)
            .WithMessage($"The {label} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)} characters.")
            .OverridePropertyName(name);
    }
}
