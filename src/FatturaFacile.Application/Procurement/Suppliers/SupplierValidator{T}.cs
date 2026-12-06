// <copyright file="SupplierValidator{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// The rules shared by the registration and the update of a supplier (Laravel "StoreSupplierRequest" and
/// "UpdateSupplierRequest"). A registration requires the code and the name and checks the code is unique in the tenant; an
/// update validates only the fields that were sent and refuses an explicit null for the fields that always have a value.
/// </summary>
/// <typeparam name="T">The request.</typeparam>
public abstract class SupplierValidator<T> : AbstractValidator<T>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SupplierValidator{T}"/> class.
    /// </summary>
    /// <param name="read">Reads the supplier fields from the request.</param>
    /// <param name="categories">The supplier categories.</param>
    /// <param name="contacts">The contacts.</param>
    /// <param name="directory">The supplier directory.</param>
    /// <param name="creating">Whether the request registers a supplier.</param>
    protected SupplierValidator(Func<T, SupplierInput> read, IRepository<SupplierCategory> categories, IRepository<Contact> contacts, ISupplierDirectory directory, bool creating)
    {
        ArgumentNullException.ThrowIfNull(read);
        ArgumentNullException.ThrowIfNull(categories);
        ArgumentNullException.ThrowIfNull(contacts);
        ArgumentNullException.ThrowIfNull(directory);
        Identity(read, directory, creating);
        References(read, categories, contacts, directory, creating);
        Terms(read, creating);
        Lifecycle(read, creating);
    }

    private void Identity(Func<T, SupplierInput> read, ISupplierDirectory directory, bool creating)
    {
        if (creating)
        {
            _ = RuleFor(r => read(r).SupplierCode.Value)
                .NotEmpty()
                .WithMessage("The supplier code field is required.")
                .OverridePropertyName("supplier_code");
            _ = RuleFor(r => read(r).CompanyName.Value)
                .NotEmpty()
                .WithMessage("The company name field is required.")
                .OverridePropertyName("company_name");
            _ = RuleFor(r => read(r).SupplierCode.Value)
                .MustAsync(async (code, cancellationToken) => !await directory.CodeExistsAsync(code!.Trim(), cancellationToken).ConfigureAwait(false))
                .WithMessage("The supplier code has already been taken.")
                .When(r => !string.IsNullOrWhiteSpace(read(r).SupplierCode.Value))
                .OverridePropertyName("supplier_code");
        }
        else
        {
            _ = RuleFor(r => read(r).SupplierCode.Value)
                .NotEmpty()
                .WithMessage("The supplier code field must be a string.")
                .When(r => read(r).SupplierCode.HasValue)
                .OverridePropertyName("supplier_code");
            _ = RuleFor(r => read(r).CompanyName.Value)
                .NotEmpty()
                .WithMessage("The company name field must be a string.")
                .When(r => read(r).CompanyName.HasValue)
                .OverridePropertyName("company_name");
        }

        _ = RuleFor(r => read(r).SupplierCode.Value)
            .MaximumLength(Supplier.CodeMaxLength)
            .WithMessage("The supplier code field must not be greater than 50 characters.")
            .OverridePropertyName("supplier_code");
        _ = RuleFor(r => read(r).CompanyName.Value)
            .MaximumLength(Supplier.NameMaxLength)
            .WithMessage("The company name field must not be greater than 255 characters.")
            .OverridePropertyName("company_name");
        _ = RuleFor(r => read(r).VatNumber.Value)
            .MaximumLength(Supplier.IdentifierMaxLength)
            .WithMessage("The vat number field must not be greater than 50 characters.")
            .OverridePropertyName("vat_number");
        _ = RuleFor(r => read(r).FiscalCode.Value)
            .MaximumLength(Supplier.IdentifierMaxLength)
            .WithMessage("The fiscal code field must not be greater than 50 characters.")
            .OverridePropertyName("fiscal_code");
    }

    private void References(Func<T, SupplierInput> read, IRepository<SupplierCategory> categories, IRepository<Contact> contacts, ISupplierDirectory directory, bool creating)
    {
        _ = RuleFor(r => read(r).SupplierCategoryId.Value)
            .MustAsync(async (id, cancellationToken) => await categories.AnyAsync(category => category.Id == id!.Value, cancellationToken).ConfigureAwait(false))
            .WithMessage("The selected supplier category id is invalid.")
            .When(r => read(r).SupplierCategoryId.Value is not null)
            .OverridePropertyName("supplier_category_id");
        _ = RuleFor(r => read(r).ContactId.Value)
            .MustAsync(async (id, cancellationToken) => await contacts.AnyAsync(contact => contact.Id == id!.Value, cancellationToken).ConfigureAwait(false))
            .WithMessage("The selected contact id is invalid.")
            .When(r => read(r).ContactId.Value is not null)
            .OverridePropertyName("contact_id");
        if (!creating)
        {
            return;
        }

        _ = RuleFor(r => read(r).ContactId.Value)
            .MustAsync(async (id, cancellationToken) => !await directory.IsRegisteredAsync(id!.Value, cancellationToken).ConfigureAwait(false))
            .WithMessage("This contact is already a supplier.")
            .When(r => read(r).ContactId.Value is not null)
            .OverridePropertyName("contact_id");
    }

    private void Terms(Func<T, SupplierInput> read, bool creating)
    {
        if (!creating)
        {
            _ = RuleFor(r => read(r).Currency.Value)
                .NotEmpty()
                .WithMessage("The currency field must be a string.")
                .When(r => read(r).Currency.HasValue)
                .OverridePropertyName("currency");
        }

        _ = RuleFor(r => read(r).Currency.Value)
            .Length(Supplier.CurrencyLength)
            .WithMessage("The currency field must be 3 characters.")
            .When(r => !string.IsNullOrWhiteSpace(read(r).Currency.Value))
            .OverridePropertyName("currency");
        _ = RuleFor(r => read(r).PaymentTermsCode.Value)
            .MaximumLength(Supplier.PaymentTermsCodeMaxLength)
            .WithMessage("The payment terms code field must not be greater than 50 characters.")
            .OverridePropertyName("payment_terms_code");
        _ = RuleFor(r => read(r).Incoterms.Value)
            .Must(Incoterms.IsValid)
            .WithMessage("The selected incoterms is invalid.")
            .When(r => !string.IsNullOrWhiteSpace(read(r).Incoterms.Value))
            .OverridePropertyName("incoterms");
        _ = RuleFor(r => read(r).CreditLimit.Value)
            .Must(value => value >= 0m)
            .WithMessage("The credit limit field must be greater than or equal to 0.")
            .When(r => read(r).CreditLimit.Value is not null)
            .OverridePropertyName("credit_limit");
        _ = RuleFor(r => read(r).Rating.Value)
            .Must(SupplierRatings.IsValid)
            .WithMessage("The selected rating is invalid.")
            .When(r => !string.IsNullOrWhiteSpace(read(r).Rating.Value))
            .OverridePropertyName("rating");
    }

    private void Lifecycle(Func<T, SupplierInput> read, bool creating)
    {
        if (creating)
        {
            return;
        }

        _ = RuleFor(r => read(r).IsApprovedVendor.Value)
            .NotNull()
            .WithMessage("The is approved vendor field must be true or false.")
            .When(r => read(r).IsApprovedVendor.HasValue)
            .OverridePropertyName("is_approved_vendor");
        _ = RuleFor(r => read(r).Status.Value)
            .NotEmpty()
            .WithMessage("The status field must be a string.")
            .When(r => read(r).Status.HasValue)
            .OverridePropertyName("status");
        _ = RuleFor(r => read(r).Status.Value)
            .MaximumLength(Supplier.StatusMaxLength)
            .WithMessage("The status field must not be greater than 50 characters.")
            .OverridePropertyName("status");
        _ = RuleFor(r => read(r).SuspensionReason.Value)
            .MaximumLength(Supplier.SuspensionReasonMaxLength)
            .WithMessage("The suspension reason field must not be greater than 500 characters.")
            .OverridePropertyName("suspension_reason");
    }
}
