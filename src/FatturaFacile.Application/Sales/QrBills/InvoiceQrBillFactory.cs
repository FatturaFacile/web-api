// <copyright file="InvoiceQrBillFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Common.Validation;
using FatturaFacile.Application.Strategies.Swiss;
using FatturaFacile.Application.SwissFiscal;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using IQrCodeEncoder = FatturaFacile.Application.Common.Interfaces.IQrCodeEncoder;

namespace FatturaFacile.Application.Sales.QrBills;

/// <summary>
/// Builds the QR-bill of an invoice (Laravel "SwissQrBillService"). A stored reference decides its type; otherwise it is
/// derived from the company preferences and remembered on the tracked invoice, which the caller saves.
/// </summary>
/// <param name="tenants">The companies.</param>
/// <param name="contacts">The customers.</param>
/// <param name="addresses">The addresses of the customers.</param>
/// <param name="encoder">The QR encoder.</param>
/// <param name="translator">The translations of the message.</param>
public sealed class InvoiceQrBillFactory(
    IRepository<Tenant> tenants,
    IRepository<Contact> contacts,
    IRepository<ContactAddress> addresses,
    IQrCodeEncoder encoder,
    ITranslator translator)
{
    private const int NameMaxLength = 70;
    private const int StreetMaxLength = 70;
    private const int NumberMaxLength = 16;
    private const int PostalCodeMaxLength = 16;
    private const int CityMaxLength = 35;
    private const int MessageMaxLength = 140;
    private const int QrReferenceLength = 27;
    private const string CreditorReferencePrefix = "RF";

    /// <summary>
    /// Builds the bill.
    /// </summary>
    /// <param name="invoice">The tracked invoice.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The bill.</returns>
    /// <exception cref="BusinessRuleViolationException">The data cannot produce a valid QR-bill.</exception>
    public Task<InvoiceQrBill> BuildAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return BuildCoreAsync(invoice, cancellationToken);
    }

    private static SwissCreditorAccount Account(Tenant tenant, Invoice invoice)
    {
        if (SwissCreditorAccounts.Candidates(tenant).Count == 0)
        {
            throw InvoiceQrBillErrors.Because(InvoiceQrBillErrors.MissingCreditorIban);
        }

        var stored = IbanValidator.Normalize(invoice.QrReference);
        var account = stored.Length > 0 ? Stored(tenant, stored) : SwissCreditorAccounts.Derive(tenant, invoice.InvoiceNumber, invoice.Id);
        return account ?? throw InvoiceQrBillErrors.Because(InvoiceQrBillErrors.InvalidCreditorIban);
    }

    /// <summary>
    /// A QR reference needs the QR-IBAN, a creditor reference needs a regular IBAN. The creditor reference check digits
    /// are verified with the rest of the SIX rules.
    /// </summary>
    /// <param name="tenant">The company.</param>
    /// <param name="reference">The stored reference.</param>
    /// <returns>The account that goes with the reference.</returns>
    /// <exception cref="BusinessRuleViolationException">The reference is invalid or no account goes with it.</exception>
    private static SwissCreditorAccount Stored(Tenant tenant, string reference)
    {
        var isQrReference = reference.Length == QrReferenceLength && reference.All(char.IsAsciiDigit);
        var valid = isQrReference
            ? SwissPaymentReference.IsValidQrReference(reference)
            : reference.StartsWith(CreditorReferencePrefix, StringComparison.Ordinal);
        if (!valid)
        {
            throw InvoiceQrBillErrors.Because(InvoiceQrBillErrors.InvalidReference);
        }

        var account = isQrReference ? SwissCreditorAccounts.QrAccount(tenant) : SwissCreditorAccounts.StandardAccount(tenant);
        var type = isQrReference ? QrBillReferenceTypes.QrReference : QrBillReferenceTypes.CreditorReference;
        return account is null
            ? throw InvoiceQrBillErrors.Because(InvoiceQrBillErrors.ReferenceMismatch)
            : new SwissCreditorAccount(account, type, reference);
    }

    private static SwissQrBillAddress Creditor(Tenant tenant)
    {
        var address = SwissCreditorAddresses.From(tenant)
            ?? throw InvoiceQrBillErrors.Because(InvoiceQrBillErrors.MissingCreditorAddress);
        return Complete(address.Name, address.Street, address.HouseNumber, address.PostalCode, address.Town, address.Country)
            ?? throw InvoiceQrBillErrors.Because(InvoiceQrBillErrors.MissingCreditorAddress);
    }

    private static SwissQrBillAddress? Complete(string? name, string? street, string? number, string? postalCode, string? city, string country)
    {
        var cleanName = SwissQrText.Clean(name, NameMaxLength);
        var cleanStreet = SwissQrText.Clean(street, StreetMaxLength);
        var cleanNumber = SwissQrText.Clean(number, NumberMaxLength);
        var cleanPostalCode = SwissQrText.Clean(postalCode, PostalCodeMaxLength);
        var cleanCity = SwissQrText.Clean(city, CityMaxLength);
        var houseNumber = cleanNumber.Length > 0 ? cleanNumber : null;
        string[] required = [cleanName, cleanStreet, cleanPostalCode, cleanCity];
        return Array.Exists(required, value => value.Length == 0)
            ? null
            : new SwissQrBillAddress(cleanName, cleanStreet, houseNumber, cleanPostalCode, cleanCity, country.ToUpperInvariant());
    }

    private async Task<InvoiceQrBill> BuildCoreAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        var tenantId = invoice.TenantId ?? Guid.Empty;
        var tenant = await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Tenant), tenantId);
        if (invoice.Currency is not ("CHF" or "EUR"))
        {
            throw InvoiceQrBillErrors.Because(InvoiceQrBillErrors.InvalidCurrency);
        }

        var amount = Math.Round(invoice.TotalGross - invoice.TotalPaid, 2, MidpointRounding.AwayFromZero);
        if (amount <= 0m)
        {
            throw InvoiceQrBillErrors.Because(InvoiceQrBillErrors.InvalidAmount);
        }

        var account = Account(tenant, invoice);
        var creditor = Creditor(tenant);
        var debtor = await DebtorAsync(invoice.ContactId, cancellationToken).ConfigureAwait(false);
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = invoice.InvoiceNumber };
        var message = await translator.TranslateAsync("qr_bill.additional_message", locale: null, parameters, cancellationToken).ConfigureAwait(false)
            ?? ("Invoice " + invoice.InvoiceNumber);
        var request = new SwissQrBillRequest(
            account.Iban,
            creditor,
            amount,
            invoice.Currency,
            debtor,
            account.ReferenceType,
            account.Reference,
            SwissQrText.Clean(message, MessageMaxLength));

        var violations = SwissQrBillPayloadBuilder.Validate(request);
        if (violations.Count > 0)
        {
            throw InvoiceQrBillErrors.Because(InvoiceQrBillErrors.ValidationFailed, violations);
        }

        if (account.Reference.Length > 0 && !string.Equals(invoice.QrReference, account.Reference, StringComparison.Ordinal))
        {
            invoice.RememberQrReference(account.Reference);
        }

        var payload = QrBillRules.Payload(request, billInformation: null);
        return new InvoiceQrBill(request, payload, encoder.Encode(payload));
    }

    /// <summary>
    /// The debtor is optional: it is printed only when the customer has a complete address.
    /// </summary>
    /// <param name="contactId">The customer.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The debtor, or <see langword="null"/>.</returns>
    private async Task<SwissQrBillAddress?> DebtorAsync(Guid contactId, CancellationToken cancellationToken)
    {
        var contact = await contacts.GetByIdAsync(contactId, cancellationToken).ConfigureAwait(false);
        if (contact is null)
        {
            return null;
        }

        var rows = await addresses.ListAsync(a => a.ContactId == contactId, cancellationToken).ConfigureAwait(false);
        var address = rows
            .OrderByDescending(a => string.Equals(a.Type, ContactAddressTypes.Billing, StringComparison.Ordinal))
            .ThenByDescending(a => a.IsDefault)
            .ThenBy(a => a.Id)
            .FirstOrDefault();
        return address is null
            ? null
            : Complete(contact.DisplayName, address.Street, address.HouseNumber, address.PostalCode, address.City, address.Country);
    }
}
