// <copyright file="AddSupplierDocumentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Validates the registration of a supplier document (Laravel "StoreSupplierDocumentRequest").
/// </summary>
public sealed class AddSupplierDocumentCommandValidator : AbstractValidator<AddSupplierDocumentCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AddSupplierDocumentCommandValidator"/> class.
    /// </summary>
    public AddSupplierDocumentCommandValidator()
    {
        _ = RuleFor(r => r.Input.DocumentType.Value)
            .NotEmpty()
            .WithMessage("The document type field is required.")
            .OverridePropertyName("document_type");
        _ = RuleFor(r => r.Input.DocumentType.Value)
            .MaximumLength(SupplierDocument.TypeMaxLength)
            .WithMessage("The document type field must not be greater than 50 characters.")
            .OverridePropertyName("document_type");
        _ = RuleFor(r => r.Input.Reference.Value)
            .MaximumLength(SupplierDocument.ReferenceMaxLength)
            .WithMessage("The reference field must not be greater than 150 characters.")
            .OverridePropertyName("reference");
        _ = RuleFor(r => r.Input.IssuedAt.Value)
            .Must(value => ProcurementInputs.StrictDay(value) is not null)
            .WithMessage("The issued at field must match the format Y-m-d.")
            .When(r => !string.IsNullOrWhiteSpace(r.Input.IssuedAt.Value))
            .OverridePropertyName("issued_at");
        _ = RuleFor(r => r.Input.ExpiresAt.Value)
            .Must(value => ProcurementInputs.StrictDay(value) is not null)
            .WithMessage("The expires at field must match the format Y-m-d.")
            .When(r => !string.IsNullOrWhiteSpace(r.Input.ExpiresAt.Value))
            .OverridePropertyName("expires_at");
        _ = RuleFor(r => r.Input.ExpiresAt.Value)
            .Must((request, value) => ProcurementInputs.StrictDay(value)!.Value >= ProcurementInputs.StrictDay(request.Input.IssuedAt.Value)!.Value)
            .WithMessage("The expires at field must be a date after or equal to issued at.")
            .When(r => ProcurementInputs.StrictDay(r.Input.ExpiresAt.Value) is not null && ProcurementInputs.StrictDay(r.Input.IssuedAt.Value) is not null)
            .OverridePropertyName("expires_at");
        _ = RuleFor(r => r.Input.IsMandatory.Value)
            .NotNull()
            .WithMessage("The is mandatory field must be true or false.")
            .When(r => r.Input.IsMandatory.HasValue)
            .OverridePropertyName("is_mandatory");
        _ = RuleFor(r => r.Input.Notes.Value)
            .MaximumLength(SupplierDocument.NotesMaxLength)
            .WithMessage("The notes field must not be greater than 2000 characters.")
            .OverridePropertyName("notes");
    }
}
