// <copyright file="SupplierProfileInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FluentValidation;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The field rules of the master data (Laravel "UpdateSupplierProfileRequest").</summary>
public sealed class SupplierProfileInputValidator : AbstractValidator<SupplierProfileInput>
{
    /// <summary>Initializes a new instance of the <see cref="SupplierProfileInputValidator"/> class.</summary>
    public SupplierProfileInputValidator()
    {
        _ = RuleFor(i => i.CountryCode).NotEmpty().Must(c => SupplierMasterRules.Countries.Contains(c, StringComparer.Ordinal)).OverridePropertyName("country_code");
        _ = RuleFor(i => i.LegalName).NotEmpty().MaximumLength(255).OverridePropertyName("legal_name");
        _ = RuleFor(i => i.SupplierType).NotEmpty().Must(t => SupplierMasterRules.SupplierTypes.Contains(t, StringComparer.Ordinal)).OverridePropertyName("supplier_type");
        OneOf(i => i.QualificationStatus, MasterStatusMap.MasterStatuses, "qualification_status");
        OneOf(i => i.AvsStatus, SupplierMasterRules.AvsStatuses, "avs_status");
        OneOf(i => i.SuvaStatus, SupplierMasterRules.SuvaStatuses, "suva_status");
        OneOf(i => i.QrReferenceType, ["QRR", "SCOR", "NON"], "qr_reference_type");
        OneOf(i => i.RegimeFiscale, SupplierMasterRules.RegimiFiscali, "regime_fiscale");
        OneOf(i => i.WithholdingReasonCode, SupplierMasterRules.WithholdingReasonCodes, "withholding_reason_code");
        OneOf(i => i.PensionFundType, SupplierMasterRules.PensionFundTypes, "pension_fund_type");
        _ = RuleFor(i => i.TradeName).MaximumLength(255).OverridePropertyName("trade_name");
        _ = RuleFor(i => i.QualificationNotes).MaximumLength(2000).OverridePropertyName("qualification_notes");
        _ = RuleFor(i => i.Currency).Length(3).OverridePropertyName("currency");
        _ = RuleFor(i => i.Incoterms).MaximumLength(10).OverridePropertyName("incoterms");
        _ = RuleFor(i => i.PaymentTermsCode).MaximumLength(50).OverridePropertyName("payment_terms_code");
        _ = RuleFor(i => i.DefaultPaymentMethod).MaximumLength(40).OverridePropertyName("default_payment_method");
        _ = RuleFor(i => i.MinimumOrderValue).GreaterThanOrEqualTo(0m).OverridePropertyName("minimum_order_value");
        _ = RuleFor(i => i.LeadTimeDays).InclusiveBetween(0, 3650).OverridePropertyName("lead_time_days");
        _ = RuleFor(i => i.ChVatRate).Must(r => r is null || SupplierMasterRules.SwissVatRates.Contains(r.Value)).OverridePropertyName("ch_vat_rate");
        _ = RuleFor(i => i.SuvaNumber).MaximumLength(40).OverridePropertyName("suva_number");
        _ = RuleFor(i => i.LegalForm).MaximumLength(40).OverridePropertyName("legal_form");
        _ = RuleFor(i => i.LegalSeat).MaximumLength(150).OverridePropertyName("legal_seat");
        _ = RuleFor(i => i.ClearingNumber).MaximumLength(10).OverridePropertyName("clearing_number");
        _ = RuleFor(i => i.Bic).Matches("^[A-Za-z]{6}[A-Za-z0-9]{2}([A-Za-z0-9]{3})?$", System.Text.RegularExpressions.RegexOptions.ExplicitCapture).When(i => !string.IsNullOrEmpty(i.Bic)).OverridePropertyName("bic");
        Identifiers();
        Children();
    }

    private void OneOf(Expression<Func<SupplierProfileInput, string?>> field, IReadOnlyCollection<string> allowed, string name) =>
        _ = RuleFor(field).Must(v => string.IsNullOrEmpty(v) || allowed.Contains(v, StringComparer.Ordinal)).OverridePropertyName(name);

    private void Identifiers()
    {
        _ = RuleFor(i => i.UidNumber).NotEmpty().When(i => string.Equals(i.CountryCode, "CH", StringComparison.Ordinal)).OverridePropertyName("uid_number");
        _ = RuleFor(i => i.UidNumber).Must(v => string.IsNullOrEmpty(v) || SupplierIdentifiers.SwissUid(v) is not null).WithMessage("supplier_master.validation.uid_invalid").OverridePropertyName("uid_number");
        _ = RuleFor(i => i.Iban).Must(v => string.IsNullOrEmpty(v) || SupplierIdentifiers.Iban(v) is not null).WithMessage("supplier_master.validation.iban_invalid").OverridePropertyName("iban");
        _ = RuleFor(i => i.PartitaIva).NotEmpty().When(i => string.Equals(i.CountryCode, "IT", StringComparison.Ordinal) && string.IsNullOrEmpty(i.CodiceFiscale)).OverridePropertyName("partita_iva");
        _ = RuleFor(i => i.PartitaIva).Must(v => string.IsNullOrEmpty(v) || SupplierIdentifiers.PartitaIva(v) is not null).WithMessage("supplier_master.validation.partita_iva_invalid").OverridePropertyName("partita_iva");
        _ = RuleFor(i => i.CodiceFiscale).Must(v => string.IsNullOrEmpty(v) || SupplierIdentifiers.CodiceFiscale(v) is not null).WithMessage("supplier_master.validation.codice_fiscale_invalid").OverridePropertyName("codice_fiscale");
        _ = RuleFor(i => i.SdiCode).Must(v => string.IsNullOrEmpty(v) || SupplierIdentifiers.IsSdiCode(v)).WithMessage("supplier_master.validation.sdi_code_invalid").OverridePropertyName("sdi_code");
        _ = RuleFor(i => i.PecEmail).EmailAddress().MaximumLength(255).When(i => !string.IsNullOrEmpty(i.PecEmail)).OverridePropertyName("pec_email");
        _ = RuleFor(i => i.WithholdingRate).NotNull().When(i => i.WithholdingEnabled == true).OverridePropertyName("withholding_rate");
        _ = RuleFor(i => i.WithholdingRate).InclusiveBetween(0m, 100m).OverridePropertyName("withholding_rate");
        _ = RuleFor(i => i.WithholdingTaxableBasePercent).InclusiveBetween(0m, 100m).OverridePropertyName("withholding_taxable_base_percent");
        _ = RuleFor(i => i.WithholdingReasonCode).NotEmpty().When(i => i.WithholdingEnabled == true).OverridePropertyName("withholding_reason_code");
        _ = RuleFor(i => i.PensionFundType).NotEmpty().When(i => i.PensionFundEnabled == true).OverridePropertyName("pension_fund_type");
        _ = RuleFor(i => i.PensionFundRate).NotNull().When(i => i.PensionFundEnabled == true).OverridePropertyName("pension_fund_rate");
        _ = RuleFor(i => i.PensionFundRate).InclusiveBetween(0m, 100m).OverridePropertyName("pension_fund_rate");
    }

    private void Children()
    {
        _ = RuleFor(i => i.Addresses).Must(a => a is null || a.Count <= 20).OverridePropertyName("addresses");
        _ = RuleForEach(i => i.Addresses).NotNull().OverridePropertyName("addresses");
        _ = RuleForEach(i => i.Addresses).ChildRules(a =>
        {
            _ = a.RuleFor(x => x.AddressType).NotEmpty().Must(t => SupplierMasterRules.AddressTypes.Contains(t, StringComparer.Ordinal)).OverridePropertyName("address_type");
            _ = a.RuleFor(x => x.Street).NotEmpty().MaximumLength(255).OverridePropertyName("street");
            _ = a.RuleFor(x => x.PostalCode).NotEmpty().MaximumLength(20).OverridePropertyName("postal_code");
            _ = a.RuleFor(x => x.City).NotEmpty().MaximumLength(120).OverridePropertyName("city");
            _ = a.RuleFor(x => x.Province).MaximumLength(60).OverridePropertyName("province");
            _ = a.RuleFor(x => x.CountryCode).NotEmpty().Length(2).OverridePropertyName("country_code");
        }).OverridePropertyName("addresses");
        _ = RuleFor(i => i.Contacts).Must(c => c is null || c.Count <= 50).OverridePropertyName("contacts");
        _ = RuleForEach(i => i.Contacts).NotNull().OverridePropertyName("contacts");
        _ = RuleForEach(i => i.Contacts).ChildRules(c =>
        {
            _ = c.RuleFor(x => x.ContactType).NotEmpty().Must(t => SupplierMasterRules.ContactTypes.Contains(t, StringComparer.Ordinal)).OverridePropertyName("contact_type");
            _ = c.RuleFor(x => x.Name).NotEmpty().MaximumLength(255).OverridePropertyName("name");
            _ = c.RuleFor(x => x.Email).EmailAddress().MaximumLength(255).When(x => !string.IsNullOrEmpty(x.Email)).OverridePropertyName("email");
            _ = c.RuleFor(x => x.Phone).MaximumLength(50).OverridePropertyName("phone");
            _ = c.RuleFor(x => x.JobTitle).MaximumLength(100).OverridePropertyName("job_title");
        }).OverridePropertyName("contacts");
    }
}
