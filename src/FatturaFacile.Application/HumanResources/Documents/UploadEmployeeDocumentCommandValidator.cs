// <copyright file="UploadEmployeeDocumentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Documents;

/// <summary>Validates <see cref="UploadEmployeeDocumentCommand"/>.</summary>
public sealed class UploadEmployeeDocumentCommandValidator : AbstractValidator<UploadEmployeeDocumentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UploadEmployeeDocumentCommandValidator"/> class.</summary>
    /// <param name="clock">The clock.</param>
    public UploadEmployeeDocumentCommandValidator(TimeProvider clock)
    {
        this.Check<UploadEmployeeDocumentCommand>((command, failures) => DocumentUploadValidation.Check(failures, command, DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime)));
    }
}
