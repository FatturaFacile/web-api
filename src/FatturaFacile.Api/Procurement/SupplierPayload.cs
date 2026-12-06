// <copyright file="SupplierPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.Suppliers;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The body of the registration and of the update of a supplier: supplier_code, company_name, vat_number, fiscal_code,
/// supplier_category_id, contact_id, currency, payment_terms_code, incoterms, credit_limit, rating, is_approved_vendor, status,
/// suspension_reason and metadata.
/// </summary>
public sealed class SupplierPayload
{
    private readonly JsonFieldReader _reader;
    private readonly SupplierInput _input;

    private SupplierPayload(JsonFieldReader reader, SupplierInput input)
    {
        _reader = reader;
        _input = input;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static SupplierPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var input = new SupplierInput
        {
            SupplierCode = reader.ReadString(body, "supplier_code"),
            CompanyName = reader.ReadString(body, "company_name"),
            VatNumber = reader.ReadString(body, "vat_number"),
            FiscalCode = reader.ReadString(body, "fiscal_code"),
            SupplierCategoryId = reader.ReadGuid(body, "supplier_category_id"),
            ContactId = reader.ReadGuid(body, "contact_id"),
            Currency = reader.ReadString(body, "currency"),
            PaymentTermsCode = reader.ReadString(body, "payment_terms_code"),
            Incoterms = reader.ReadString(body, "incoterms"),
            CreditLimit = reader.ReadDecimal(body, "credit_limit"),
            Rating = reader.ReadString(body, "rating"),
            IsApprovedVendor = reader.ReadBoolean(body, "is_approved_vendor"),
            Status = reader.ReadString(body, "status"),
            SuspensionReason = reader.ReadString(body, "suspension_reason"),
            Metadata = reader.ReadObject(body, "metadata"),
        };
        return new SupplierPayload(reader, input);
    }

    /// <summary>
    /// Builds the registration command once the types and the rules are checked.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CreateSupplierCommand> EnsureCreateAsync(IValidator<CreateSupplierCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new CreateSupplierCommand(_input), validator, cancellationToken);

    /// <summary>
    /// Builds the update command once the types and the rules are checked.
    /// </summary>
    /// <param name="id">The supplier of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<UpdateSupplierCommand> EnsureUpdateAsync(Guid id, IValidator<UpdateSupplierCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new UpdateSupplierCommand(id, _input), validator, cancellationToken);
}
