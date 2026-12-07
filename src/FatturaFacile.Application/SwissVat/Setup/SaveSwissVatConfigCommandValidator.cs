// <copyright file="SaveSwissVatConfigCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Domain.SwissVat;
using FluentValidation;

namespace FatturaFacile.Application.SwissVat.Setup;

/// <summary>
/// Validates <see cref="SaveSwissVatConfigCommand"/> with the rules of Laravel "UpsertSwissVatConfigRequest": the accounting method,
/// the consideration basis and the reporting frequency are required and in their vocabulary; the flat rates are between 0.1 and 10;
/// the rounding mode is in its vocabulary; the texts have their maximum lengths; the currency has three letters; the threshold is
/// not negative.
/// </summary>
public sealed class SaveSwissVatConfigCommandValidator : AbstractValidator<SaveSwissVatConfigCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SaveSwissVatConfigCommandValidator"/> class.
    /// </summary>
    public SaveSwissVatConfigCommandValidator()
    {
        Vocabulary(c => c.AccountingMethod.Value, "accounting_method", "accounting method", SwissVatVocabulary.IsAccountingMethod);
        Vocabulary(c => c.ConsiderationBasis.Value, "consideration_basis", "consideration basis", SwissVatVocabulary.IsConsiderationBasis);
        Vocabulary(c => c.ReportingFrequency.Value, "reporting_frequency", "reporting frequency", SwissVatVocabulary.IsReportingFrequency);
        _ = When(c => c.RoundingMode.Value is not null, () =>
            RuleFor(c => c.RoundingMode.Value)
                .Must(SwissVatVocabulary.IsRoundingMode)
                .WithMessage("The selected rounding mode is invalid.")
                .OverridePropertyName("rounding_mode"));
        Rate(c => c.SssRatePrimary.Value, "sss_rate_primary", "sss rate primary");
        Rate(c => c.SssRateSecondary.Value, "sss_rate_secondary", "sss rate secondary");
        _ = RuleFor(c => c.UidMwst.Value).AtMost(SwissVatConfig.UidMaxLength, "uid mwst").OverridePropertyName("uid_mwst");
        _ = RuleFor(c => c.SssSectorPrimary.Value).AtMost(SwissVatConfig.SectorMaxLength, "sss sector primary").OverridePropertyName("sss_sector_primary");
        _ = RuleFor(c => c.SssSectorSecondary.Value).AtMost(SwissVatConfig.SectorMaxLength, "sss sector secondary").OverridePropertyName("sss_sector_secondary");
        _ = RuleFor(c => c.Canton.Value).AtMost(SwissVatConfig.CantonMaxLength, "canton").OverridePropertyName("canton");
        _ = When(c => c.DefaultCurrency.Value is not null, () =>
            RuleFor(c => c.DefaultCurrency.Value)
                .Must(currency => currency!.Trim().Length == SwissVatConfig.CurrencyLength)
                .WithMessage("The default currency field must be 3 characters.")
                .OverridePropertyName("default_currency"));
        _ = When(c => c.BezugsteuerThresholdChf.Value is not null, () =>
            RuleFor(c => c.BezugsteuerThresholdChf.Value)
                .GreaterThanOrEqualTo(0m)
                .WithMessage("The bezugsteuer threshold chf field must be at least 0.")
                .OverridePropertyName("bezugsteuer_threshold_chf"));
    }

    private void Vocabulary(Func<SaveSwissVatConfigCommand, string?> value, string field, string label, Func<string?, bool> isValid) =>
        RuleFor(c => value(c))
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage($"The {label} field is required.")
            .Must(isValid)
            .WithMessage($"The selected {label} is invalid.")
            .OverridePropertyName(field);

    private void Rate(Func<SaveSwissVatConfigCommand, decimal?> value, string field, string label) =>
        RuleFor(c => value(c))
            .Cascade(CascadeMode.Stop)
            .GreaterThanOrEqualTo(SwissVatConfig.MinSssRate)
            .WithMessage($"The {label} field must be at least 0.1.")
            .LessThanOrEqualTo(SwissVatConfig.MaxSssRate)
            .WithMessage($"The {label} field must not be greater than 10.")
            .When(c => value(c) is not null)
            .OverridePropertyName(field);
}
