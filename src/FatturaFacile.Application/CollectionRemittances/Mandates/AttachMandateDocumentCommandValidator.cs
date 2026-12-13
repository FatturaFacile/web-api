// <copyright file="AttachMandateDocumentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Treasury.Common;
using FluentValidation;

namespace FatturaFacile.Application.CollectionRemittances.Mandates;

/// <summary>Validates <see cref="AttachMandateDocumentCommand"/>.</summary>
public sealed class AttachMandateDocumentCommandValidator : AbstractValidator<AttachMandateDocumentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AttachMandateDocumentCommandValidator"/> class.</summary>
    /// <param name="time">The clock.</param>
    public AttachMandateDocumentCommandValidator(TimeProvider time)
    {
        ArgumentNullException.ThrowIfNull(time);
        this.Check((command, failures) =>
        {
            if (command.Document is { } document)
            {
                TreasuryUploadRules.Check(failures, "document", document, "pdf", "png", "jpg", "jpeg");
            }
            else
            {
                ContractRules.Add(failures, "document", "The document field is required.");
            }

            if (command.SignedAt.Value > DateOnly.FromDateTime(time.GetUtcNow().UtcDateTime))
            {
                ContractRules.Add(failures, "signed_at", "The signed at field must be a date before or equal to today.");
            }
        });
    }
}
