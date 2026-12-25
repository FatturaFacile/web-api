// <copyright file="AttachAgreementContractCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Validates <see cref="AttachAgreementContractCommand"/>.</summary>
public sealed class AttachAgreementContractCommandValidator : AbstractValidator<AttachAgreementContractCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AttachAgreementContractCommandValidator"/> class.</summary>
    public AttachAgreementContractCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(AttachAgreementContractCommand command, ValidationContext<AttachAgreementContractCommand> context)
    {
        if (command.File is not { Content.Length: > 0 } file)
        {
            TransferPricingChecks.Missing(context, "file");
            return;
        }

        if (!AgreementContractRules.ContentTypes.ContainsKey(Path.GetExtension(file.FileName)))
        {
            context.AddFailure("file", "The file field must be a file of type: pdf, png, jpg, jpeg, doc, docx.");
        }

        if (file.Content.Length > AgreementContractRules.MaxKilobytes * 1024)
        {
            context.AddFailure("file", string.Create(CultureInfo.InvariantCulture, $"The file field must not be greater than {AgreementContractRules.MaxKilobytes} kilobytes."));
        }
    }
}
