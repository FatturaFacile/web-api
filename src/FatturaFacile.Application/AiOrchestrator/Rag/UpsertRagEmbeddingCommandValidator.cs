// <copyright file="UpsertRagEmbeddingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.AiOrchestrator;
using FluentValidation;

namespace FatturaFacile.Application.AiOrchestrator.Rag;

/// <summary>
/// Validates <see cref="UpsertRagEmbeddingCommand"/> (the rules of the Laravel "UpsertRagEmbeddingRequest").
/// </summary>
public sealed class UpsertRagEmbeddingCommandValidator : AbstractValidator<UpsertRagEmbeddingCommand>
{
    /// <summary>The longest text of a record.</summary>
    public const int TextMaxLength = 500_000;

    /// <summary>
    /// Initializes a new instance of the <see cref="UpsertRagEmbeddingCommandValidator"/> class.
    /// </summary>
    public UpsertRagEmbeddingCommandValidator()
    {
        _ = RuleFor(c => c.SourceEntityType)
            .Must(value => !string.IsNullOrWhiteSpace(value)).WithMessage("The source entity type field is required.")
            .MaximumLength(RagVectorDocumentChunk.SourceTypeMaxLength).WithMessage(LengthMessage("source entity type", RagVectorDocumentChunk.SourceTypeMaxLength))
            .OverridePropertyName("source_entity_type");
        _ = RuleFor(c => c.SourceEntityId)
            .Must(value => !string.IsNullOrWhiteSpace(value)).WithMessage("The source entity id field is required.")
            .MaximumLength(RagVectorDocumentChunk.SourceIdMaxLength).WithMessage(LengthMessage("source entity id", RagVectorDocumentChunk.SourceIdMaxLength))
            .OverridePropertyName("source_entity_id");
        _ = RuleFor(c => c.Text.HasValue)
            .Must(present => present).WithMessage("The text field must be present.")
            .OverridePropertyName("text");
        _ = RuleFor(c => c.Text.Value)
            .MaximumLength(TextMaxLength).WithMessage(LengthMessage("text", TextMaxLength))
            .When(c => c.Text.HasValue)
            .OverridePropertyName("text");
        _ = RuleFor(c => c.RequiredRbacPermission)
            .MaximumLength(RagVectorDocumentChunk.PermissionMaxLength).WithMessage(LengthMessage("required rbac permission", RagVectorDocumentChunk.PermissionMaxLength))
            .OverridePropertyName("required_rbac_permission");
    }

    private static string LengthMessage(string label, int length) =>
        $"The {label} field must not be greater than {length.ToString(CultureInfo.InvariantCulture)} characters.";
}
