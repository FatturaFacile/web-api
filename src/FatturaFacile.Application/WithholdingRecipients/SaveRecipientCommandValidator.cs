// <copyright file="SaveRecipientCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.TaxPayments;
using FatturaFacile.Domain.WithholdingRecipients;
using FluentValidation;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Validates <see cref="SaveRecipientCommand"/>.</summary>
public sealed class SaveRecipientCommandValidator : AbstractValidator<SaveRecipientCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveRecipientCommandValidator"/> class.</summary>
    /// <param name="clock">The clock.</param>
    public SaveRecipientCommandValidator(IDateTimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        _ = RuleFor(c => c).Custom((command, context) => Validate(command, context, DateOnly.FromDateTime(clock.UtcNow)));
    }

    private static void Validate(SaveRecipientCommand command, ValidationContext<SaveRecipientCommand> context, DateOnly today)
    {
        var creating = command.Id is null;
        TaxPaymentChecks.Present(context, "display_name", command.DisplayName, creating);
        TaxPaymentChecks.Present(context, "regime", command.Regime, creating);
        TaxPaymentChecks.Present(context, "firr_enabled", command.FirrEnabled, required: false);
        TaxPaymentChecks.Present(context, "is_cultural_sector", command.IsCulturalSector, required: false);
        TaxPaymentChecks.Present(context, "is_active", command.IsActive, required: false);
        TaxPaymentChecks.Text(context, "display_name", command.DisplayName.Value, 200);
        TaxPaymentChecks.OneOf(context, "regime", command.Regime.Value, RecipientRegimes.All);
        TaxPaymentChecks.Text(context, "tax_code", command.TaxCode.Value, 20);
        TaxPaymentChecks.Text(context, "vat_number", command.VatNumber.Value, 20);
        TaxPaymentChecks.Text(context, "avs_number", command.AvsNumber.Value, 20);
        TaxPaymentChecks.OneOf(context, "enasarco_mandate", command.EnasarcoMandate.Value, EnasarcoMandates.All);
        TaxPaymentChecks.OneOf(context, "activity_type", command.ActivityType.Value, RecipientActivityTypes.All);
        TaxPaymentChecks.OneOf(context, "cu_causal", command.CuCausal.Value, RecipientCuCausals.All);
        TaxPaymentChecks.Text(context, "notes", command.Notes.Value, 2000);
        TwoLetters(context, "country_of_residence", command.CountryOfResidence.Value);
        TwoLetters(context, "canton", command.Canton.Value);
        if (command.BirthDate.Value >= today)
        {
            context.AddFailure("birth_date", "The birth date field must be a date before today.");
        }

        RecipientChecks.Amount(context, "third_party_ytd_income", command.ThirdPartyYtdIncome.Value);
        RecipientChecks.Year(context, "third_party_income_year", command.ThirdPartyIncomeYear.Value);
        RecipientChecks.Required(context, "third_party_income_year", command.ThirdPartyYtdIncome.Value is not null && command.ThirdPartyIncomeYear.Value is null);
    }

    private static void TwoLetters(ValidationContext<SaveRecipientCommand> context, string field, string? value)
    {
        if (!string.IsNullOrEmpty(value) && value.Length != 2)
        {
            context.AddFailure(field, $"The {field.Replace('_', ' ')} field must be 2 characters.");
        }
    }
}
