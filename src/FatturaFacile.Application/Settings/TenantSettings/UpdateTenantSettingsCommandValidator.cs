// <copyright file="UpdateTenantSettingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Settings.TenantSettings;

/// <summary>
/// Validates <see cref="UpdateTenantSettingsCommand"/> (Laravel "SettingsController@updateTenant" rules). A field is
/// checked only when it was supplied with a value.
/// </summary>
public sealed class UpdateTenantSettingsCommandValidator : AbstractValidator<UpdateTenantSettingsCommand>
{
    private const int NameMaxLength = 255;
    private const int FiscalCodeMaxLength = 16;
    private const int VatNumberMaxLength = 30;
    private const int UidNumberMaxLength = 20;

    private readonly IRepository<Tenant> _tenants;
    private readonly ITenantProvider _tenantProvider;

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateTenantSettingsCommandValidator"/> class.
    /// </summary>
    /// <param name="tenants">The tenant repository, to check the VAT number is not used by another tenant.</param>
    /// <param name="tenantProvider">The active tenant.</param>
    /// <param name="translator">The translator of the messages Laravel localizes.</param>
    public UpdateTenantSettingsCommandValidator(IRepository<Tenant> tenants, ITenantProvider tenantProvider, ITranslator translator)
    {
        ArgumentNullException.ThrowIfNull(translator);
        _tenants = tenants;
        _tenantProvider = tenantProvider;

        _ = RuleFor(c => c.Name.Value).MaximumLength(NameMaxLength).OverridePropertyName("name");
        _ = RuleFor(c => c.LegalName.Value).MaximumLength(NameMaxLength).OverridePropertyName("legal_name");
        _ = RuleFor(c => c.FiscalCode.Value).MaximumLength(FiscalCodeMaxLength).OverridePropertyName("fiscal_code");
        _ = RuleFor(c => c.VatNumber.Value)
            .MaximumLength(VatNumberMaxLength)
            .MustAsync(IsVatNumberAvailableAsync)
            .WithMessage("The vat number has already been taken.")
            .When(c => c.VatNumber.Value is not null)
            .OverridePropertyName("vat_number");
        _ = RuleFor(c => c.UidNumber.Value).MaximumLength(UidNumberMaxLength).OverridePropertyName("uid_number");

        _ = When(c => c.Country.HasValue, () =>
            RuleFor(c => c.Country.Value)
                .NotEmpty()
                .Must(SupportedCountries.IsSupported)
                .WithMessage("The selected country is invalid.")
                .OverridePropertyName("country"));

        _ = RuleFor(c => c.DefaultCurrency.Value)
            .Length(Tenant.CurrencyLength)
            .When(c => c.DefaultCurrency.Value is not null)
            .OverridePropertyName("default_currency");

        _ = RuleFor(c => c.Iban.Value).MaximumLength(Tenant.IbanMaxLength).OverridePropertyName("iban");
        _ = RuleFor(c => c.QrIban.Value)
            .MaximumLength(Tenant.IbanMaxLength)
            .OverridePropertyName("qr_iban");
        _ = RuleFor(c => c.QrIban.Value)
            .CustomAsync(async (value, context, cancellationToken) =>
            {
                if (value is not null && !IbanChecks.IsValidQrIban(value))
                {
                    var message = await translator.TranslateAsync("qr_bill.errors.invalid_qr_iban", cancellationToken: cancellationToken).ConfigureAwait(false);
                    context.AddFailure("qr_iban", message ?? "The QR-IBAN is not valid: it must be a Swiss or Liechtenstein IBAN with an institution identifier between 30000 and 31999.");
                }
            });

        _ = RuleFor(c => c.QrrPrefix.Value)
            .Matches(@"^\d{1,6}$")
            .WithMessage("The qrr prefix field format is invalid.")
            .When(c => c.QrrPrefix.Value is not null)
            .OverridePropertyName("qrr_prefix");
        _ = RuleFor(c => c.DefaultReferenceType.Value)
            .Must(QrReferenceTypes.IsValid)
            .WithMessage("The selected default reference type is invalid.")
            .When(c => c.DefaultReferenceType.Value is not null)
            .OverridePropertyName("default_reference_type");
        _ = RuleFor(c => c.QrBillPerforation.Value)
            .Must(QrBillPerforations.IsValid)
            .WithMessage("The selected qr bill perforation is invalid.")
            .When(c => c.QrBillPerforation.Value is not null)
            .OverridePropertyName("qr_bill_perforation");

        _ = RuleFor(c => c.SdiCode.Value)
            .Length(Tenant.SdiCodeLength)
            .When(c => c.SdiCode.Value is not null)
            .OverridePropertyName("sdi_code");
        _ = RuleFor(c => c.PecEmail.Value)
            .EmailAddress()
            .When(c => c.PecEmail.Value is not null)
            .OverridePropertyName("pec_email");

        _ = RuleFor(c => c.CustomsApprovedExporterNumber.Value).MaximumLength(Tenant.ExporterNumberMaxLength).OverridePropertyName("customs_approved_exporter_number");
        _ = RuleFor(c => c.RexExporterNumber.Value).MaximumLength(Tenant.ExporterNumberMaxLength).OverridePropertyName("rex_exporter_number");
        _ = RuleFor(c => c.EoriNumber.Value)
            .MaximumLength(Tenant.EoriMaxLength)
            .Must(FiscalIdentifiers.IsValidEori)
            .WithMessage("The eori number is not a formally valid EORI number (e.g. IT12345678901, CHE123456788).")
            .When(c => c.EoriNumber.Value is not null)
            .OverridePropertyName("eori_number");

        _ = When(c => c.Settings.Value is not null, () =>
        {
            _ = RuleFor(c => c.Settings.Value!)
                .Must(settings => IsAllowed(settings, "regime_fiscale", TaxRegimes.IsValid))
                .WithMessage("The selected settings.regime_fiscale is invalid.")
                .OverridePropertyName("settings.regime_fiscale");
            _ = RuleFor(c => c.Settings.Value!)
                .Must(settings => IsAllowed(settings, "enasarco_agent_type", EnasarcoAgentTypes.IsValid))
                .WithMessage("The selected settings.enasarco_agent_type is invalid.")
                .OverridePropertyName("settings.enasarco_agent_type");
        });
    }

    private static bool IsAllowed(IReadOnlyDictionary<string, JsonElement> settings, string key, Func<string?, bool> isValid)
    {
        return !settings.TryGetValue(key, out var value)
            || value.ValueKind == JsonValueKind.Null
            || (value.ValueKind == JsonValueKind.String && isValid(value.GetString()));
    }

    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "Translated to SQL UPPER(); 'ToUpperInvariant' has no translation.")]
    [SuppressMessage("Meziantou.Analyzer", "MA0011:IFormatProvider is missing", Justification = "Translated to SQL UPPER().")]
    [SuppressMessage("Meziantou.Analyzer", "MA0001:StringComparison is missing", Justification = "Translated to SQL UPPER().")]
    private async Task<bool> IsVatNumberAvailableAsync(string? value, CancellationToken cancellationToken)
    {
        var compact = FiscalIdentifiers.CompactVatNumber(value);
        if (compact.Length == 0)
        {
            return true;
        }

        var italian = "IT" + compact;
        var self = _tenantProvider.TenantId ?? Guid.Empty;
        var taken = await _tenants.AnyAsync(
            t => t.Id != self
                && t.VatNumber != null
                && (t.VatNumber.Replace(" ", string.Empty).Replace(".", string.Empty).Replace("-", string.Empty).ToUpper() == compact
                    || t.VatNumber.Replace(" ", string.Empty).Replace(".", string.Empty).Replace("-", string.Empty).ToUpper() == italian),
            cancellationToken).ConfigureAwait(false);
        return !taken;
    }
}
