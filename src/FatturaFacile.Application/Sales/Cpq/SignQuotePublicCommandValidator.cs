// <copyright file="SignQuotePublicCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Validates <see cref="SignQuotePublicCommand"/> (Laravel "SignQuoteOnlineRequest").
/// </summary>
public sealed class SignQuotePublicCommandValidator : AbstractValidator<SignQuotePublicCommand>
{
    /// <summary>
    /// The maximum length of the name and of the role of the signer and of a typed signature.
    /// </summary>
    public const int SignerMaxLength = 150;

    /// <summary>
    /// The maximum length of the purchase order number.
    /// </summary>
    public const int PurchaseOrderMaxLength = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="SignQuotePublicCommandValidator"/> class.
    /// </summary>
    public SignQuotePublicCommandValidator()
    {
        _ = RuleFor(c => c.SignerName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The signer name field is required.")
            .MaximumLength(SignerMaxLength)
            .WithMessage("The signer name field must not be greater than 150 characters.")
            .OverridePropertyName("signer_name");
        _ = RuleFor(c => c.SignerRole)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The signer role field is required.")
            .MaximumLength(SignerMaxLength)
            .WithMessage("The signer role field must not be greater than 150 characters.")
            .OverridePropertyName("signer_role");
        _ = RuleFor(c => c.PurchaseOrderNumber)
            .MaximumLength(PurchaseOrderMaxLength)
            .WithMessage("The purchase order number field must not be greater than 100 characters.")
            .OverridePropertyName("purchase_order_number");
        _ = RuleFor(c => c.SignatureType)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The signature type field is required.")
            .Must(type => string.Equals(type, QuoteSignatureStatuses.Drawn, StringComparison.Ordinal) || string.Equals(type, QuoteSignatureStatuses.Typed, StringComparison.Ordinal))
            .WithMessage("The selected signature type is invalid.")
            .OverridePropertyName("signature_type");
        _ = When(c => string.Equals(c.SignatureType, QuoteSignatureStatuses.Drawn, StringComparison.Ordinal), () =>
            RuleFor(c => c.SignatureData)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("The signature data field is required.")
                .Must(PngSignature.IsValid)
                .WithMessage($"The signature must be a PNG image no larger than {PngSignature.MaxKilobytes} KB.")
                .OverridePropertyName("signature_data"));
        _ = When(c => !string.Equals(c.SignatureType, QuoteSignatureStatuses.Drawn, StringComparison.Ordinal), () =>
            RuleFor(c => c.SignatureData)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("The signature data field is required.")
                .MaximumLength(SignerMaxLength)
                .WithMessage("The signature data field must not be greater than 150 characters.")
                .OverridePropertyName("signature_data"));
        _ = RuleFor(c => c.SelectedOptionalItemIds).Custom((ids, context) =>
        {
            for (var index = 0; index < (ids?.Count ?? 0); index++)
            {
                if (!Guid.TryParse(ids![index], out _))
                {
                    context.AddFailure(
                        string.Create(CultureInfo.InvariantCulture, $"selected_optional_item_ids.{index}"),
                        "The selected optional item ids field must be a valid UUID.");
                }
            }
        });
        _ = RuleFor(c => c.AcceptTerms)
            .Must(accepted => accepted == true)
            .WithMessage("The accept terms field must be accepted.")
            .OverridePropertyName("accept_terms");
    }
}
