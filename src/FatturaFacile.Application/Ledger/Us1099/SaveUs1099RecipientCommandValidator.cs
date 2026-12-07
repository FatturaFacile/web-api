// <copyright file="SaveUs1099RecipientCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Domain.Ledger;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Us1099;

/// <summary>
/// Validates <see cref="SaveUs1099RecipientCommand"/> (Laravel "Us1099Controller@storeRecipient" and "updateRecipient"): the name is
/// required on creation and cannot be blanked on an update; the texts have their maximum lengths, the number types and forms are
/// known, the taxpayer identification number has the format of an EIN or an SSN and the state is made of two letters.
/// </summary>
public sealed class SaveUs1099RecipientCommandValidator : AbstractValidator<SaveUs1099RecipientCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SaveUs1099RecipientCommandValidator"/> class.
    /// </summary>
    public SaveUs1099RecipientCommandValidator()
    {
        _ = When(c => c.Id is null || c.Name.HasValue, () =>
            RuleFor(c => c.Name.Value)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("The name field is required.")
                .AtMost(Us1099Recipient.NameMaxLength, "name")
                .OverridePropertyName("name"));
        _ = RuleFor(c => c.BusinessName.Value).AtMost(Us1099Recipient.NameMaxLength, "business name").OverridePropertyName("business_name");
        _ = RuleFor(c => c.TinType.Value)
            .Must(Us1099Vocabulary.IsTinType)
            .When(c => c.TinType.HasValue)
            .WithMessage("The selected tin type is invalid.")
            .OverridePropertyName("tin_type");
        _ = RuleFor(c => c.Tin.Value)
            .Must(Us1099Vocabulary.IsTin)
            .When(c => c.Tin.Value is not null)
            .WithMessage("The tin field format is invalid.")
            .OverridePropertyName("tin");
        _ = RuleFor(c => c.AddressLine.Value).AtMost(Us1099Recipient.NameMaxLength, "address line").OverridePropertyName("address_line");
        _ = RuleFor(c => c.City.Value).AtMost(Us1099Recipient.CityMaxLength, "city").OverridePropertyName("city");
        _ = RuleFor(c => c.State.Value)
            .StateCode()
            .When(c => c.State.Value is not null)
            .OverridePropertyName("state");
        _ = RuleFor(c => c.Zip.Value).AtMost(Us1099Recipient.ZipMaxLength, "zip").OverridePropertyName("zip");
        _ = RuleFor(c => c.DefaultForm.Value)
            .Must(Us1099Vocabulary.IsForm)
            .When(c => c.DefaultForm.HasValue)
            .WithMessage("The selected default form is invalid.")
            .OverridePropertyName("default_form");
        _ = RuleFor(c => c.IsExempt.Value)
            .NotNull()
            .When(c => c.IsExempt.HasValue)
            .WithMessage("The is exempt field must be true or false.")
            .OverridePropertyName("is_exempt");
    }
}
