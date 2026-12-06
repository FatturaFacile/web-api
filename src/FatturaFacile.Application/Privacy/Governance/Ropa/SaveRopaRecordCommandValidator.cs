// <copyright file="SaveRopaRecordCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Privacy.Governance.Ropa;

/// <summary>
/// Validates <see cref="SaveRopaRecordCommand"/> with the rules of Laravel "RopaRecordRequest".
/// </summary>
public sealed class SaveRopaRecordCommandValidator : AbstractValidator<SaveRopaRecordCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SaveRopaRecordCommandValidator"/> class.
    /// </summary>
    /// <param name="records">The activity repository.</param>
    public SaveRopaRecordCommandValidator(IRepository<RopaRecord> records)
    {
        _ = RuleFor(c => c.ActivityCode.Value)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The activity code field is required.")
            .MaximumLength(RopaRecord.CodeMaxLength)
            .WithMessage("The activity code field must not be greater than 40 characters.")
            .MustAsync(async (command, code, cancellationToken) =>
                !await records.AnyAsync(r => r.ActivityCode == code && r.Id != (command.Id ?? Guid.Empty), cancellationToken).ConfigureAwait(false))
            .WithMessage("The activity code has already been taken.")
            .OverridePropertyName("activity_code")
            .When(c => c.Id is null || c.ActivityCode.HasValue);
        RuleRequiredText(c => c.ActivityName.HasValue, c => c.ActivityName.Value, "activity_name", RopaRecord.NameMaxLength);
        RuleRequiredText(c => c.Purpose.HasValue, c => c.Purpose.Value, "purpose", RopaRecord.PurposeMaxLength);
        _ = RuleFor(c => c.LegalBasis.Value)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The legal basis field is required.")
            .Must(RopaLegalBases.IsValid)
            .WithMessage("The selected legal basis is invalid.")
            .OverridePropertyName("legal_basis")
            .When(c => c.Id is null || c.LegalBasis.HasValue);
        _ = RuleFor(c => c.RetentionPeriodMonths.Value)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The retention period months field is required.")
            .InclusiveBetween(0, RopaRecord.MaxRetentionMonths)
            .WithMessage("The retention period months field must be between 0 and 1200.")
            .OverridePropertyName("retention_period_months")
            .When(c => c.Id is null || c.RetentionPeriodMonths.HasValue);
        _ = RuleFor(c => c.RetentionLegalReference.Value)
            .MaximumLength(RopaRecord.ReferenceMaxLength)
            .WithMessage("The retention legal reference field must not be greater than 500 characters.")
            .OverridePropertyName("retention_legal_reference")
            .When(c => c.RetentionLegalReference.Value is not null);
        RuleList(c => c.DataSubjectCategories.Value, "data_subject_categories", RopaRecord.CategoryMaxLength);
        RuleList(c => c.PersonalDataCategories.Value, "personal_data_categories", RopaRecord.CategoryMaxLength);
        RuleList(c => c.RecipientCategories.Value, "recipient_categories", RopaRecord.CategoryMaxLength);
        RuleList(c => c.TechnicalOrganizationalMeasures.Value, "technical_organizational_measures", RopaRecord.MeasureMaxLength);
        _ = RuleFor(c => c.CrossBorderTransfers.Value).Custom(ValidateTransfers);
    }

    private static void ValidateTransfers(IReadOnlyList<RopaCrossBorderTransferInput>? transfers, ValidationContext<SaveRopaRecordCommand> context)
    {
        for (var index = 0; transfers is not null && index < transfers.Count; index++)
        {
            var key = "cross_border_transfers." + index.ToString(CultureInfo.InvariantCulture);
            var transfer = transfers[index];
            if (string.IsNullOrWhiteSpace(transfer.CountryCode))
            {
                context.AddFailure(key + ".country_code", $"The {key}.country_code field is required.");
            }
            else if (transfer.CountryCode.Length > RopaRecord.CountryCodeMaxLength)
            {
                context.AddFailure(key + ".country_code", $"The {key}.country_code field must not be greater than 8 characters.");
            }

            if (transfer.AdequacyDecision is null)
            {
                context.AddFailure(key + ".adequacy_decision", $"The {key}.adequacy_decision field is required.");
            }

            if (string.IsNullOrWhiteSpace(transfer.SafeguardMechanism))
            {
                context.AddFailure(key + ".safeguard_mechanism", $"The {key}.safeguard_mechanism field is required.");
            }
            else if (transfer.SafeguardMechanism.Length > RopaRecord.SafeguardMaxLength)
            {
                context.AddFailure(key + ".safeguard_mechanism", $"The {key}.safeguard_mechanism field must not be greater than 255 characters.");
            }
        }
    }

    private void RuleRequiredText(Func<SaveRopaRecordCommand, bool> present, Func<SaveRopaRecordCommand, string?> value, string key, int max)
    {
        var label = key.Replace('_', ' ');
        _ = RuleFor(c => value(c))
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage($"The {label} field is required.")
            .MaximumLength(max)
            .WithMessage($"The {label} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)} characters.")
            .OverridePropertyName(key)
            .When(c => c.Id is null || present(c));
    }

    private void RuleList(Func<SaveRopaRecordCommand, IReadOnlyList<string>?> list, string key, int max)
    {
        var label = key.Replace('_', ' ');
        _ = RuleFor(c => list(c))
            .Must(items => items!.All(item => item.Length <= max))
            .WithMessage($"The {label} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)} characters.")
            .OverridePropertyName(key)
            .When(c => list(c) is not null);
    }
}
