// <copyright file="AddDocumentVersionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>Validates a new version.</summary>
public sealed class AddDocumentVersionCommandValidator : AbstractValidator<AddDocumentVersionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AddDocumentVersionCommandValidator"/> class.</summary>
    public AddDocumentVersionCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "change_note", command.ChangeNote, Presence.Optional, 2000);
            DocumentUploadRules.Check(failures, command.File);
        });
    }
}
