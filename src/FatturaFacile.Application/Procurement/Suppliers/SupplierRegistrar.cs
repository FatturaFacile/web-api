// <copyright file="SupplierRegistrar.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Registers a supplier (Laravel "ProcurementService::createSupplier"): the supplier extends a contact, which is created as a
/// supplier contact when the request names none, and an approved vendor starts active.
/// </summary>
/// <param name="suppliers">The suppliers.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="tenants">The active tenant.</param>
public sealed class SupplierRegistrar(IRepository<Supplier> suppliers, IRepository<Contact> contacts, ITenantProvider tenants)
{
    /// <summary>
    /// The country of a contact created for a supplier.
    /// </summary>
    public const string DefaultCountry = "IT";

    /// <summary>
    /// Serializes the metadata of a request, or the empty object when it has none.
    /// </summary>
    /// <param name="metadata">The metadata of the request.</param>
    /// <returns>The JSON object.</returns>
    public static string MetadataJson(IReadOnlyDictionary<string, JsonElement>? metadata) =>
        metadata is null ? Supplier.EmptyMetadata : JsonSerializer.Serialize(metadata);

    /// <summary>
    /// Adds a supplier (and its contact when needed); the changes are saved by the caller.
    /// </summary>
    /// <param name="input">The validated registration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new supplier.</returns>
    public Task<Supplier> RegisterAsync(SupplierInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return RegisterCoreAsync(input, cancellationToken);
    }

    private static string? ContactIdentifier(string? value)
    {
        var normalized = Contact.NormalizeIdentifier(value);
        return normalized is { Length: > 0 and <= Contact.IdentifierMaxLength } ? normalized : null;
    }

    private async Task<Supplier> RegisterCoreAsync(SupplierInput input, CancellationToken cancellationToken)
    {
        var name = ProcurementInputs.Text(input.CompanyName.Value)!;
        var vat = ProcurementInputs.Text(input.VatNumber.Value);
        var fiscal = ProcurementInputs.Text(input.FiscalCode.Value);
        var contactId = input.ContactId.Value;
        if (contactId is null)
        {
            var contact = new Contact(ContactTypes.Supplier, DefaultCountry);
            contact.AssignTenant(tenants.TenantId);
            contact.SetLegalProfile(LegalTypes.Company, name, firstName: null, lastName: null);
            contact.SetFiscalIdentifiers(ContactIdentifier(vat), ContactIdentifier(fiscal), uidNumber: null, eoriNumber: null);
            await contacts.AddAsync(contact, cancellationToken).ConfigureAwait(false);
            contactId = contact.Id;
        }

        var supplier = new Supplier(contactId.Value, ProcurementInputs.Text(input.SupplierCode.Value)!, name);
        supplier.AssignTenant(tenants.TenantId);
        supplier.SetIdentity(supplier.SupplierCode, name, vat, fiscal);
        supplier.SetCommercialTerms(
            ProcurementInputs.Text(input.Currency.Value) ?? Supplier.DefaultCurrency,
            ProcurementInputs.Text(input.PaymentTermsCode.Value),
            ProcurementInputs.Text(input.Incoterms.Value),
            input.CreditLimit.Value ?? 0m,
            ProcurementInputs.Text(input.Rating.Value) ?? SupplierRatings.B);
        supplier.SetCategory(input.SupplierCategoryId.Value);
        supplier.SetMetadata(MetadataJson(input.Metadata.Value));
        if (input.IsApprovedVendor.Value == true)
        {
            supplier.Approve();
        }

        await suppliers.AddAsync(supplier, cancellationToken).ConfigureAwait(false);
        return supplier;
    }
}
