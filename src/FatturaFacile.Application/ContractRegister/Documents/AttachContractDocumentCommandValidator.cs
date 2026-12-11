// <copyright file="AttachContractDocumentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ContractRegister.Documents;

/// <summary>
/// Validates <see cref="AttachContractDocumentCommand"/>.
/// </summary>
public sealed class AttachContractDocumentCommandValidator : AbstractValidator<AttachContractDocumentCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AttachContractDocumentCommandValidator"/> class.
    /// </summary>
    public AttachContractDocumentCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Filled(failures, "document_id", command.DocumentId, Presence.Required));
    }
}
