// <copyright file="AddDocumentVersionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Documents;

/// <summary>Validates <see cref="AddDocumentVersionCommand"/>.</summary>
public sealed class AddDocumentVersionCommandValidator : AbstractValidator<AddDocumentVersionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AddDocumentVersionCommandValidator"/> class.</summary>
    public AddDocumentVersionCommandValidator()
    {
        this.Check<AddDocumentVersionCommand>((command, failures) => DocumentUploadValidation.Check(failures, command));
    }
}
