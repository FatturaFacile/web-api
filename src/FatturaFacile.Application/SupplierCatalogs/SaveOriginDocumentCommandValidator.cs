// <copyright file="SaveOriginDocumentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SupplierCatalogs;
using FluentValidation;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Rules of <see cref="SaveOriginDocumentCommand"/>.</summary>
public sealed class SaveOriginDocumentCommandValidator : AbstractValidator<SaveOriginDocumentCommand>
{
    private const int MaxFileBytes = 10 * 1024 * 1024;

    /// <summary>
    /// Initializes a new instance of the <see cref="SaveOriginDocumentCommandValidator"/> class.
    /// </summary>
    public SaveOriginDocumentCommandValidator()
    {
        _ = RuleFor(c => c.Input.SupplierId).NotNull().When(c => c.Id is null).OverridePropertyName("supplier_id");
        _ = RuleFor(c => c.Input.SupplierId).Null().When(c => c.Id is not null).OverridePropertyName("supplier_id");
        _ = RuleFor(c => c.Input.DocumentType).NotEmpty().When(c => c.Id is null).OverridePropertyName("document_type");
        _ = RuleFor(c => c.Input.DocumentType).Must(v => v is null || CatalogVocabulary.DocumentTypes.Contains(v, StringComparer.Ordinal)).OverridePropertyName("document_type");
        _ = RuleFor(c => c.Input.Number).NotEmpty().When(c => c.Id is null).OverridePropertyName("number");
        _ = RuleFor(c => c.Input.Number).MaximumLength(80).OverridePropertyName("number");
        _ = RuleFor(c => c.Input.IssueDate).NotNull().When(c => c.Id is null).OverridePropertyName("issue_date");
        _ = RuleFor(c => c.Input.ValidUntil).Must((c, until) => until is null || c.Input.IssueDate is null || until >= c.Input.IssueDate).OverridePropertyName("valid_until");
        _ = RuleFor(c => c.Input.IssuingAuthority).MaximumLength(160).OverridePropertyName("issuing_authority");
        _ = RuleFor(c => c.Input.AgreementCode).MaximumLength(60).OverridePropertyName("agreement_code");
        _ = RuleFor(c => c.Input.Status).Must(v => v is null || string.Equals(v, CatalogVocabulary.DocumentActive, StringComparison.Ordinal) || string.Equals(v, CatalogVocabulary.DocumentRevoked, StringComparison.Ordinal)).OverridePropertyName("status");
        _ = RuleFor(c => c.Input.Notes).MaximumLength(2000).OverridePropertyName("notes");
        _ = RuleFor(c => c.Input.ItemIds).Must(v => v is null || v.Count <= 500).OverridePropertyName("item_ids");
        _ = RuleFor(c => c.Input.File).Must(f => f is null || (f.Content.Length is > 0 and <= MaxFileBytes && OriginDocumentHandlers.ContentType(f.FileName) is not null)).OverridePropertyName("file");
    }
}
