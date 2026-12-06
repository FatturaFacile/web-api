SUPPLIER_CONTACT_MEMBERS = [
    """    private static Contact NewContact(string companyName, string? vatNumber, string? fiscalCode)
    {
        var country = vatNumber is { Length: >= 2 } && char.IsAsciiLetter(vatNumber[0]) && char.IsAsciiLetter(vatNumber[1])
            ? vatNumber[..2].ToUpperInvariant()
            : DefaultCountry;
        var contact = new Contact(ContactTypes.Supplier, country);
        contact.SetLegalProfile(legalType: null, companyName, firstName: null, lastName: null);
        try
        {
            contact.SetFiscalIdentifiers(vatNumber, fiscalCode, uidNumber: null, eoriNumber: null);
        }
        catch (ArgumentException)
        {
            throw BuyingFieldErrors.Invalid(vatNumber is null ? "fiscal_code" : "vat_number", "The identifier format is invalid.");
        }

        return contact;
    }""",
]

SPECS = [
    dict(name="CreateSupplier", ns="Suppliers", kind="cmd-existing", result="SupplierDto", hdoc="registers the supplier master of a contact (Laravel \"ProcurementService::createSupplier\"): a new contact when none is given",
         usings=["AutoMapper", "FatturaFacile.Application.Abstractions", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Crm", "FatturaFacile.Domain.Repositories"],
         deps=[("IRepository<Supplier>", "suppliers"), ("IRepository<SupplierCategory>", "categories"), ("IRepository<Contact>", "contacts"), ("ITenantProvider", "tenants"), ("IUnitOfWork", "unitOfWork"), ("IMapper", "mapper")],
         consts=["    /// <summary>\n    /// The country of the contact created for a supplier whose VAT number carries no country prefix.\n    /// </summary>\n    public const string DefaultCountry = \"IT\";"],
         members=SUPPLIER_CONTACT_MEMBERS,
         body="""
var code = request.SupplierCode.Value!.Trim();
if (await suppliers.AnyAsync(s => s.SupplierCode == code, cancellationToken).ConfigureAwait(false))
{
    throw BuyingFieldErrors.Invalid("supplier_code", "The supplier code has already been taken.");
}

if (request.SupplierCategoryId.Value is { } categoryId && !await categories.AnyAsync(c => c.Id == categoryId, cancellationToken).ConfigureAwait(false))
{
    throw BuyingFieldErrors.Selected("supplier_category_id");
}

var companyName = request.CompanyName.Value!.Trim();
Guid contactId;
if (request.ContactId.Value is { } given)
{
    if (!await contacts.AnyAsync(c => c.Id == given, cancellationToken).ConfigureAwait(false))
    {
        throw BuyingFieldErrors.Selected("contact_id");
    }

    if (await suppliers.AnyAsync(s => s.Id == given, cancellationToken).ConfigureAwait(false))
    {
        throw BuyingFieldErrors.Invalid("contact_id", "This contact is already a supplier.");
    }

    contactId = given;
}
else
{
    var contact = NewContact(companyName, request.VatNumber.Value, request.FiscalCode.Value);
    contact.AssignTenant(tenants.TenantId);
    await contacts.AddAsync(contact, cancellationToken).ConfigureAwait(false);
    contactId = contact.Id;
}

var approved = request.IsApprovedVendor.Value ?? false;
var supplier = new Supplier(contactId)
{
    ContactId = contactId,
    SupplierCategoryId = request.SupplierCategoryId.Value,
    SupplierCode = code,
    CompanyName = companyName,
    VatNumber = request.VatNumber.Value,
    FiscalCode = request.FiscalCode.Value,
    Currency = (request.Currency.Value ?? "EUR").ToUpperInvariant(),
    PaymentTermsCode = request.PaymentTermsCode.Value,
    Incoterms = request.Incoterms.Value,
    Status = approved ? SupplierStatuses.Approved : SupplierStatuses.Active,
    IsApprovedVendor = approved,
    CreditLimit = Math.Round(request.CreditLimit.Value ?? 0m, 2, MidpointRounding.AwayFromZero),
    Rating = request.Rating.Value ?? BuyingRatings.B,
    Metadata = request.Metadata.Value?.GetRawText() ?? "{}",
};
supplier.AssignTenant(tenants.TenantId);
await suppliers.AddAsync(supplier, cancellationToken).ConfigureAwait(false);
_ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
return mapper.Map<SupplierDto>(supplier);
"""),
    dict(name="UpdateSupplier", ns="Suppliers", kind="cmd-existing", result="SupplierDto", hdoc="changes the fields that the request sends (Laravel \"SupplierPolicy::update\": 403 while a workflow locks the supplier)",
         usings=["AutoMapper", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Crm", "FatturaFacile.Domain.Exceptions", "FatturaFacile.Domain.Repositories"],
         deps=[("IRepository<Supplier>", "suppliers"), ("IRepository<SupplierCategory>", "categories"), ("IRepository<Contact>", "contacts"), ("IUnitOfWork", "unitOfWork"), ("IMapper", "mapper")],
         body="""
var supplier = await suppliers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
    ?? throw EntityNotFoundException.For(nameof(Supplier), request.Id);
if (supplier.IsLocked)
{
    throw new ForbiddenAccessException(DeleteSupplierCommandHandler.LockedCode, "The supplier is locked by an approval workflow.");
}

if (request.SupplierCategoryId.Value is { } categoryId && !await categories.AnyAsync(c => c.Id == categoryId, cancellationToken).ConfigureAwait(false))
{
    throw BuyingFieldErrors.Selected("supplier_category_id");
}

if (request.ContactId.Value is { } contactId && !await contacts.AnyAsync(c => c.Id == contactId, cancellationToken).ConfigureAwait(false))
{
    throw BuyingFieldErrors.Selected("contact_id");
}

supplier.SupplierCode = request.SupplierCode.Value?.Trim() ?? supplier.SupplierCode;
supplier.CompanyName = request.CompanyName.Value?.Trim() ?? supplier.CompanyName;
supplier.VatNumber = request.VatNumber.HasValue ? request.VatNumber.Value : supplier.VatNumber;
supplier.FiscalCode = request.FiscalCode.HasValue ? request.FiscalCode.Value : supplier.FiscalCode;
supplier.SupplierCategoryId = request.SupplierCategoryId.HasValue ? request.SupplierCategoryId.Value : supplier.SupplierCategoryId;
supplier.ContactId = request.ContactId.HasValue ? request.ContactId.Value : supplier.ContactId;
supplier.Currency = request.Currency.Value?.ToUpperInvariant() ?? supplier.Currency;
supplier.PaymentTermsCode = request.PaymentTermsCode.HasValue ? request.PaymentTermsCode.Value : supplier.PaymentTermsCode;
supplier.Incoterms = request.Incoterms.HasValue ? request.Incoterms.Value : supplier.Incoterms;
supplier.CreditLimit = request.CreditLimit.Value is { } limit ? Math.Round(limit, 2, MidpointRounding.AwayFromZero) : supplier.CreditLimit;
supplier.Rating = request.Rating.HasValue ? request.Rating.Value ?? supplier.Rating : supplier.Rating;
supplier.IsApprovedVendor = request.IsApprovedVendor.Value ?? supplier.IsApprovedVendor;
supplier.Status = request.Status.Value ?? supplier.Status;
supplier.Metadata = request.Metadata.Value?.GetRawText() ?? supplier.Metadata;
suppliers.Update(supplier);
_ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
return mapper.Map<SupplierDto>(supplier);
"""),
]
