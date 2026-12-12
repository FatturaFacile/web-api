// <copyright file="AttachSddMandateDocumentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Treasury.Common;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.SddMandates;

/// <summary>Validates <see cref="AttachSddMandateDocumentCommand"/>.</summary>
public sealed class AttachSddMandateDocumentCommandValidator : AbstractValidator<AttachSddMandateDocumentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AttachSddMandateDocumentCommandValidator"/> class.</summary>
    public AttachSddMandateDocumentCommandValidator()
    {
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
        });
    }
}
