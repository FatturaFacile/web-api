// <copyright file="SaveBlanketAgreementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Crm;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.BlanketAgreements;

/// <summary>
/// Validates <see cref="SaveBlanketAgreementCommand"/> with the rules of Laravel "BlanketAgreementRequest": the customer, the
/// type, the validity period and the lines are required on create only.
/// </summary>
public sealed class SaveBlanketAgreementCommandValidator : OptionalFieldValidator<SaveBlanketAgreementCommand>
{
    private const int CurrencyLength = 3;
    private const decimal MaxPercentage = 100m;

    private readonly IRepository<Contact> _contacts;
    private readonly IProductLookup _products;

    /// <summary>
    /// Initializes a new instance of the <see cref="SaveBlanketAgreementCommandValidator"/> class.
    /// </summary>
    /// <param name="contacts">The contact repository.</param>
    /// <param name="products">The product lookup.</param>
    public SaveBlanketAgreementCommandValidator(IRepository<Contact> contacts, IProductLookup products)
    {
        _contacts = contacts;
        _products = products;
        AddHeaderRules();
        AddTermRules();
        AddLineRules();
    }

    private static string Required(string field) => $"The {Label(field)} field is required.";

    private void AddHeaderRules()
    {
        _ = RuleFor(c => c.ContactId.Value).NotNull().WithMessage(Required("contact_id")).When(c => c.Id is null || c.ContactId.HasValue).OverridePropertyName("contact_id");
        _ = When(c => c.ContactId.Value is not null, () =>
            RuleFor(c => c.ContactId.Value)
                .MustAsync((id, cancellationToken) => _contacts.AnyAsync(contact => contact.Id == id, cancellationToken))
                .WithMessage("The selected contact id is invalid.")
                .OverridePropertyName("contact_id"));
        RequiredChoice(c => c.AgreementType, "agreement_type", BlanketAgreementTypes.All, c => c.Id is null);
        _ = RuleFor(c => c.ValidFrom.Value).NotNull().WithMessage(Required("valid_from")).When(c => c.Id is null || c.ValidFrom.HasValue).OverridePropertyName("valid_from");
        _ = RuleFor(c => c.ValidTo.Value).NotNull().WithMessage(Required("valid_to")).When(c => c.Id is null || c.ValidTo.HasValue).OverridePropertyName("valid_to");
        _ = RuleFor(c => c.ValidTo.Value)
            .Must((command, validTo) => command.ValidFrom.Value is not { } validFrom || validTo >= validFrom)
            .WithMessage("The valid to field must be a date after or equal to valid from.")
            .When(c => c.ValidTo.Value is not null)
            .OverridePropertyName("valid_to");
    }

    private void AddTermRules()
    {
        _ = RuleFor(c => c.CurrencyCode.Value)
            .Must(code => code!.Trim().Length == CurrencyLength)
            .WithMessage("The currency code field must be 3 characters.")
            .When(c => c.CurrencyCode.Value is not null)
            .OverridePropertyName("currency_code");
        _ = RuleFor(c => c.ExchangeRate.Value)
            .Must(rate => rate > 0m)
            .WithMessage("The exchange rate field must be greater than 0.")
            .When(c => c.ExchangeRate.Value is not null)
            .OverridePropertyName("exchange_rate");
        Choice(c => c.PricingLockMode, "pricing_lock_mode", BlanketPricingLockModes.All);
        _ = RuleFor(c => c.OverReleaseTolerancePercent.Value)
            .Must(value => value >= 0m)
            .WithMessage("The over release tolerance percent field must be at least 0.")
            .When(c => c.OverReleaseTolerancePercent.Value is not null)
            .OverridePropertyName("over_release_tolerance_percent");
        _ = RuleFor(c => c.OverReleaseTolerancePercent.Value)
            .Must(value => value <= MaxPercentage)
            .WithMessage("The over release tolerance percent field must not be greater than 100.")
            .When(c => c.OverReleaseTolerancePercent.Value is >= 0m)
            .OverridePropertyName("over_release_tolerance_percent");
        AtLeast(c => c.TotalCommittedAmount, "total_committed_amount", 0m);
        Text(c => c.PaymentTerms, "payment_terms", BlanketAgreement.PaymentTermsMaxLength);
        Text(c => c.Incoterms, "incoterms", BlanketAgreement.IncotermsMaxLength);
    }

    private void AddLineRules()
    {
        _ = RuleFor(c => c.Lines.Value).NotNull().WithMessage(Required("lines")).When(c => c.Id is null || c.Lines.HasValue).OverridePropertyName("lines");
        _ = RuleFor(c => c.Lines.Value)
            .Must(lines => lines!.Count > 0)
            .WithMessage("The lines field must have at least 1 items.")
            .When(c => c.Lines.Value is not null)
            .OverridePropertyName("lines");
        _ = When(c => c.Lines.Value is { Count: > 0 }, () =>
            RuleFor(c => c.Lines.Value).CustomAsync((lines, context, cancellationToken) =>
                BlanketAgreementLineChecks.ValidateAsync(lines!, context, _products, cancellationToken)));
    }
}
