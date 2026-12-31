// <copyright file="PrintDocumentDataBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Application.Sales.QrBills;
using FatturaFacile.Application.SwissFiscal;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.CustomFields;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.ValueObjects;
using IQrCodeEncoder = FatturaFacile.Application.Common.Interfaces.IQrCodeEncoder;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Builds the variables a template reads, from a real document or from sample data for the designer.</summary>
/// <param name="documents">The documents.</param>
/// <param name="company">The company data and logo.</param>
/// <param name="contacts">The customers.</param>
/// <param name="addresses">The customer addresses.</param>
/// <param name="tenants">The company.</param>
/// <param name="tenantProvider">The current company.</param>
/// <param name="customValues">The custom field values.</param>
/// <param name="layouts">The custom field definitions.</param>
/// <param name="presenter">The custom field labels.</param>
/// <param name="translator">The translator.</param>
/// <param name="qrBills">The QR-bills of the invoices.</param>
/// <param name="encoder">The QR encoder.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "One collaborator per source of the variables.")]
public sealed class PrintDocumentDataBuilder(
    PrintDocumentReader documents,
    IPrintCompanyReader company,
    IRepository<Contact> contacts,
    IRepository<ContactAddress> addresses,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    CustomFieldValueStore customValues,
    CustomFieldLayouts layouts,
    CustomFieldPresenter presenter,
    ITranslator translator,
    InvoiceQrBillFactory qrBills,
    IQrCodeEncoder encoder)
{
    private static readonly string[] Languages = ["it", "de", "fr", "en"];

    /// <summary>Builds the data of a document.</summary>
    /// <param name="documentType">The document type.</param>
    /// <param name="id">The document.</param>
    /// <param name="locale">The wanted language, when the client names one.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The data.</returns>
    public async Task<PrintDocumentData> ForDocumentAsync(string documentType, Guid id, string? locale, CancellationToken cancellationToken)
    {
        var source = await documents.ReadAsync(documentType, id, cancellationToken).ConfigureAwait(false);
        var contact = (await contacts.ListAsync(c => c.Id == source.ContactId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var contactId = source.ContactId;
        var address = PrintContactAddresses.Pick(await addresses.ListAsync(a => a.ContactId == contactId, cancellationToken).ConfigureAwait(false));
        var language = Language(locale ?? contact?.DocumentLanguage ?? source.Locale);
        var labels = await LabelsAsync(language, cancellationToken).ConfigureAwait(false);
        var tenant = await TenantAsync(cancellationToken).ConfigureAwait(false);
        var brand = await company.ReadAsync(letterheadProfileId: null, cancellationToken).ConfigureAwait(false);

        var (documentValues, documentDisplay, _) = await CustomAsync(documentType, id, cancellationToken).ConfigureAwait(false);
        var (customerValues, customerDisplay, customerLabels) = contact is null
            ? (PrintMaps.Of(), PrintMaps.Of(), PrintMaps.Of())
            : await CustomAsync(CustomFieldEntities.Customer, contact.Id, cancellationToken).ConfigureAwait(false);

        var variables = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["_language"] = language,
            ["t"] = labels,
            ["document"] = source.Document,
            ["tenant"] = Company(tenant, brand),
            ["customer"] = PrintMaps.Of(
                ("name", contact?.DisplayName),
                ("address_lines", PrintMaps.Address(address?.Street, address?.HouseNumber, address?.PostalCode, address?.City, address?.Country)),
                ("vat_number", contact?.VatNumber),
                ("fiscal_code", contact?.FiscalCode),
                ("email", contact?.Email),
                ("phone", contact?.Phone),
                ("custom_fields", customerValues),
                ("custom_fields_display", customerDisplay),
                ("custom_field_labels", customerLabels)),
            ["lines"] = source.Lines.Cast<object?>().ToList(),
            ["totals"] = source.Totals,
            ["payment"] = source.Payment,
            ["custom"] = documentDisplay.Count > 0 ? documentDisplay : documentValues,
            ["branding"] = PrintMaps.Of(("footer", string.Empty)),
        };
        var data = new PrintDocumentData(variables, language) { Logo = Logo(brand) };
        return source.Invoice is null ? data : await WithQrBillAsync(data, source.Invoice, labels, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Builds sample data for the designer, with the own company and the names of the custom fields.</summary>
    /// <param name="documentType">The document type.</param>
    /// <param name="locale">The wanted language.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The data.</returns>
    public async Task<PrintDocumentData> SampleAsync(string documentType, string? locale, CancellationToken cancellationToken)
    {
        var language = Language(locale);
        var labels = await LabelsAsync(language, cancellationToken).ConfigureAwait(false);
        var brand = await company.ReadAsync(letterheadProfileId: null, cancellationToken).ConfigureAwait(false);
        var document = await SampleFieldsAsync(documentType, cancellationToken).ConfigureAwait(false);
        var customer = await SampleFieldsAsync(CustomFieldEntities.Customer, cancellationToken).ConfigureAwait(false);
        var variables = PrintSampleData.Variables(documentType, language, document, customer);
        variables["t"] = labels;
        var data = new PrintDocumentData(variables.AsReadOnly(), language) { Logo = Logo(brand) };
        if (!string.Equals(documentType, CustomFieldEntities.Invoice, StringComparison.Ordinal))
        {
            return data;
        }

        var request = PrintSampleData.QrBill();
        var payload = QrBillRules.Payload(request, billInformation: null);
        variables["qr"] = PrintSampleData.Qr(request);
        return data with { QrBill = new PrintQrBillData(request, payload) { Labels = QrLabels(labels) }, QrModules = encoder.Encode(payload) };
    }

    private static string Language(string? requested)
    {
        var text = string.IsNullOrWhiteSpace(requested) ? CultureInfo.CurrentUICulture.TwoLetterISOLanguageName : requested.Trim();
        var language = text.Length >= 2 ? text[..2].ToLowerInvariant() : text;
        return Languages.Contains(language, StringComparer.Ordinal) ? language : "en";
    }

    private static PrintImage? Logo(PrintCompanyData brand) => brand.Images.GetValueOrDefault("Brand.Logo");

    private static IReadOnlyDictionary<string, object?> Company(Tenant? tenant, PrintCompanyData brand)
    {
        string Value(string key) => brand.Values.GetValueOrDefault(key) ?? string.Empty;
        return PrintMaps.Of(
            ("name", Value("Brand.Name").Length > 0 ? Value("Brand.Name") : tenant?.LegalName),
            ("vat_number", Value("Company.VatNumber")),
            ("fiscal_code", tenant?.FiscalCode),
            ("iban", Value("Brand.IbanChf")),
            ("email", Value("Company.Email")),
            ("phone", Value("Company.Phone")),
            ("website", string.Empty),
            ("address_lines", PrintMaps.Address(Value("Company.Address"), number: null, Value("Company.Zip"), Value("Company.City"), Value("Company.Country"))));
    }

    private static Dictionary<string, string> QrLabels(IReadOnlyDictionary<string, object?> labels)
    {
        var keys = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [PrintQrBillLabels.Receipt] = "qr_receipt",
            [PrintQrBillLabels.PaymentPart] = "qr_payment_part",
            [PrintQrBillLabels.AccountPayableTo] = "qr_account_payable_to",
            [PrintQrBillLabels.Reference] = "qr_reference",
            [PrintQrBillLabels.AdditionalInformation] = "qr_additional_information",
            [PrintQrBillLabels.PayableBy] = "qr_payable_by",
            [PrintQrBillLabels.PayableByNameAddress] = "qr_payable_by_name",
            [PrintQrBillLabels.Currency] = "qr_currency",
            [PrintQrBillLabels.Amount] = "qr_amount",
            [PrintQrBillLabels.AcceptancePoint] = "qr_acceptance_point",
        };
        return keys.ToDictionary(
            k => k.Key,
            k => labels.GetValueOrDefault(k.Value) as string ?? PrintQrBillLabels.English(k.Key),
            StringComparer.Ordinal);
    }

    private async Task<Tenant?> TenantAsync(CancellationToken cancellationToken) =>
        tenantProvider.TenantId is { } tenantId ? await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;

    private async Task<IReadOnlyDictionary<string, object?>> LabelsAsync(string language, CancellationToken cancellationToken)
    {
        var locale = LocaleCode.ResolveBestMatch(language) ?? LocaleCode.English;
        var labels = new Dictionary<string, object?>(StringComparer.Ordinal);
        foreach (var (key, value) in await translator.GetBundleAsync(locale, "CUSTOM_FIELDS", cancellationToken).ConfigureAwait(false))
        {
            var start = key.IndexOf("LBL.", StringComparison.Ordinal);
            if (start >= 0)
            {
                labels[key[(start + 4)..]] = value;
            }
        }

        return labels;
    }

    private async Task<(IReadOnlyDictionary<string, object?> Values, IReadOnlyDictionary<string, object?> Display, IReadOnlyDictionary<string, object?> Labels)> CustomAsync(
        string entity,
        Guid recordId,
        CancellationToken cancellationToken)
    {
        var definitions = await layouts.ActiveAsync(entity, cancellationToken).ConfigureAwait(false);
        var load = await customValues.LoadAsync(entity, [recordId], cancellationToken).ConfigureAwait(false);
        var values = load(recordId);
        var presented = await presenter.PresentAsync(definitions, values, cancellationToken).ConfigureAwait(false);
        return (
            presented.CustomFields,
            presented.CustomFieldsDisplay,
            definitions.ToDictionary(d => d.Key, d => (object?)d.Label, StringComparer.Ordinal));
    }

    private async Task<IReadOnlyDictionary<string, object?>> SampleFieldsAsync(string entity, CancellationToken cancellationToken) =>
        (await layouts.ActiveAsync(entity, cancellationToken).ConfigureAwait(false))
            .ToDictionary(d => d.Key, d => (object?)d.Label, StringComparer.Ordinal);

    private async Task<PrintDocumentData> WithQrBillAsync(
        PrintDocumentData data,
        Invoice invoice,
        IReadOnlyDictionary<string, object?> labels,
        CancellationToken cancellationToken)
    {
        try
        {
            var bill = await qrBills.BuildAsync(invoice, cancellationToken).ConfigureAwait(false);
            var variables = new Dictionary<string, object?>(data.Variables, StringComparer.Ordinal) { ["qr"] = PrintSampleData.Qr(bill.Request) };
            return data with
            {
                Variables = variables,
                QrBill = new PrintQrBillData(bill.Request, bill.Payload) { Labels = QrLabels(labels) },
                QrModules = bill.Modules,
            };
        }
        catch (Exception exception) when (exception is BusinessRuleViolationException or EntityNotFoundException)
        {
            // An invoice that cannot carry a QR-bill (currency, amount, account or address) prints without the slip.
            return data;
        }
    }
}
