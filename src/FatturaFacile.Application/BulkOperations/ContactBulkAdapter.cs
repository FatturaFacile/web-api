// <copyright file="ContactBulkAdapter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Customers and suppliers.</summary>
/// <param name="repository">The contacts.</param>
/// <param name="executor">The query executor.</param>
/// <param name="tenant">The tenant.</param>
public sealed class ContactBulkAdapter(IRepository<Contact> repository, IQueryExecutor executor, ITenantProvider tenant)
    : BulkRecordAdapter<Contact>(repository, executor, tenant)
{
    private const string Suppliers = "suppliers";

    private static readonly string[] Identifiers = ["vat_number", "uid_number", "fiscal_code"];

    /// <inheritdoc/>
    public override IReadOnlyList<string> Entities { get; } = ["customers", Suppliers];

    /// <inheritdoc/>
    public override IReadOnlyList<string> ReferenceSuffixes { get; } = ["ContactId", "CustomerId", "SupplierId", "PartnerId", "ParentId", "VendorId", "CounterpartyId", "RecipientId"];

    /// <inheritdoc/>
    public override string? Canonical(string column, string? value) =>
        Identifiers.Contains(column, StringComparer.Ordinal) ? Contact.NormalizeIdentifier(value) : base.Canonical(column, value);

    /// <inheritdoc/>
    protected override IQueryable<Contact> Restrict(IQueryable<Contact> query, string entity)
    {
        var types = string.Equals(entity, Suppliers, StringComparison.Ordinal) ? ContactTypes.SupplierSide : ContactTypes.ClientSide;
        return query.Where(c => types.Contains(c.Type));
    }

    /// <inheritdoc/>
    protected override Dictionary<string, string?> Read(Contact record)
    {
        ArgumentNullException.ThrowIfNull(record);
        return new(StringComparer.Ordinal)
        {
            ["company_name"] = record.CompanyName,
            ["first_name"] = record.FirstName,
            ["last_name"] = record.LastName,
            ["email"] = record.Email,
            ["phone"] = record.Phone,
            ["country"] = record.Country,
            ["vat_number"] = record.VatNumber,
            ["uid_number"] = record.UidNumber,
            ["fiscal_code"] = record.FiscalCode,
            ["sdi_code"] = record.SdiCode,
            ["pec"] = record.Pec,
            ["iban"] = record.Iban,
            ["qr_iban"] = record.QrIban,
            ["payment_terms_days"] = Format(record.PaymentTermsDays),
            ["payment_term_id"] = record.PaymentTermId?.ToString("D"),
        };
    }

    /// <inheritdoc/>
    protected override Task<Contact> NewAsync(string entity, IReadOnlyDictionary<string, string?> values, CancellationToken cancellationToken)
    {
        var type = string.Equals(entity, Suppliers, StringComparison.Ordinal) ? ContactTypes.Supplier : ContactTypes.Customer;
        return Task.FromResult(new Contact(type, Text(values, "country")?.ToUpperInvariant() ?? "IT"));
    }

    /// <inheritdoc/>
    protected override Task ApplyAsync(Contact record, IReadOnlyDictionary<string, string?> values, IReadOnlySet<string> changed, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(record);
        if (Touches(changed, "country") && Text(values, "country") is { } country)
        {
            record.ChangeCountry(country.ToUpperInvariant());
        }

        if (Touches(changed, "company_name", "first_name", "last_name"))
        {
            record.SetLegalProfile(record.LegalType, Text(values, "company_name"), Text(values, "first_name"), Text(values, "last_name"));
        }

        if (Touches(changed, "email", "phone"))
        {
            record.SetChannels(Text(values, "email"), Text(values, "phone"));
        }

        if (Touches(changed, "vat_number", "fiscal_code", "uid_number"))
        {
            record.SetFiscalIdentifiers(Text(values, "vat_number"), Text(values, "fiscal_code"), Text(values, "uid_number"), record.EoriNumber);
        }

        if (Touches(changed, "sdi_code", "pec"))
        {
            record.SetInvoicing(Text(values, "sdi_code"), Text(values, "pec"), record.DefaultIncoterm);
        }

        if (Touches(changed, "iban", "qr_iban"))
        {
            record.SetBanking(Text(values, "iban"), Text(values, "qr_iban"));
        }

        if (Touches(changed, "payment_terms_days"))
        {
            record.SetPaymentTermsDays((int?)Number(values, "payment_terms_days"));
        }

        if (Touches(changed, "payment_term_id"))
        {
            record.SetCommercialTerms(record.PriceListId, Id(values, "payment_term_id"));
        }

        return Task.CompletedTask;
    }
}
