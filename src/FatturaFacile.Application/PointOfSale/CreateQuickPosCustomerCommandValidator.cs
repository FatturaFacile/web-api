// <copyright file="CreateQuickPosCustomerCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Validates <see cref="CreateQuickPosCustomerCommand"/>.</summary>
public sealed class CreateQuickPosCustomerCommandValidator : AbstractValidator<CreateQuickPosCustomerCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateQuickPosCustomerCommandValidator"/> class.</summary>
    public CreateQuickPosCustomerCommandValidator()
    {
        _ = RuleFor(c => c.CompanyName).NotEmpty()
            .When(c => string.IsNullOrWhiteSpace(c.FirstName) && string.IsNullOrWhiteSpace(c.LastName))
            .OverridePropertyName("company_name");
        _ = RuleFor(c => c.CompanyName).MaximumLength(160).OverridePropertyName("company_name");
        _ = RuleFor(c => c.FirstName).MaximumLength(80).OverridePropertyName("first_name");
        _ = RuleFor(c => c.LastName).MaximumLength(80).OverridePropertyName("last_name");
        _ = RuleFor(c => c.VatNumber).MaximumLength(30).OverridePropertyName("vat_number");
        _ = RuleFor(c => c.FiscalCode).MaximumLength(20).OverridePropertyName("fiscal_code");
        _ = RuleFor(c => c.SdiCode).MaximumLength(7).OverridePropertyName("sdi_code");
        _ = RuleFor(c => c.Pec).MaximumLength(160).EmailAddress().When(c => !string.IsNullOrWhiteSpace(c.Pec)).OverridePropertyName("pec");
        _ = RuleFor(c => c.Email).MaximumLength(160).EmailAddress().When(c => !string.IsNullOrWhiteSpace(c.Email)).OverridePropertyName("email");
        _ = RuleFor(c => c.UidNumber).MaximumLength(30).OverridePropertyName("uid_number");
        _ = RuleFor(c => c.Country).Matches("^[A-Za-z]{2}$").When(c => !string.IsNullOrWhiteSpace(c.Country)).OverridePropertyName("country");
        _ = When(c => c.Address is not null, () =>
        {
            _ = RuleFor(c => c.Address!.Street).NotEmpty().MaximumLength(160).OverridePropertyName("address.street");
            _ = RuleFor(c => c.Address!.HouseNumber).MaximumLength(20).OverridePropertyName("address.house_number");
            _ = RuleFor(c => c.Address!.PostalCode).NotEmpty().MaximumLength(20).OverridePropertyName("address.postal_code");
            _ = RuleFor(c => c.Address!.City).NotEmpty().MaximumLength(120).OverridePropertyName("address.city");
            _ = RuleFor(c => c.Address!.StateCanton).MaximumLength(50).OverridePropertyName("address.state_canton");
            _ = RuleFor(c => c.Address!.Country).Matches("^[A-Za-z]{2}$").When(c => !string.IsNullOrWhiteSpace(c.Address!.Country)).OverridePropertyName("address.country");
        });
    }
}
